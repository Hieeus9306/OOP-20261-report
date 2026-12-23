"""Render the four views of c3-class-tong.puml with the report's orthogonal router."""
from pathlib import Path
import re
import subprocess
from html import escape

here = Path(__file__).resolve().parent
def routed_class_svg(source):
    """Four orthogonal UML projections, each small enough to route explicitly."""
    declarations={m[3]:(m[1],m[2]) for m in re.finditer(r'^\s*((?:abstract )?class|interface) "([^"]+)" as (\w+)',source,re.M)}
    relations={}
    for line in source.splitlines():
        m=re.match(r'^(\w+) (.+?) (\w+)$',line)
        if m and m[1] in declarations and '[hidden]' not in line:
            relations[m[1],m[3]]=m[2]
    parts=['<svg xmlns="http://www.w3.org/2000/svg" width="560" height="2010" viewBox="0 0 560 2010"><rect width="560" height="2010" fill="white"/>',
        '<defs>',
        '<marker id="association" markerWidth="11" markerHeight="11" refX="10" refY="5.5" orient="auto" markerUnits="userSpaceOnUse"><path d="M1 1 L10 5.5 L1 10" fill="none" stroke="#222" stroke-width="1.4"/></marker>',
        '<marker id="inheritance" markerWidth="16" markerHeight="16" refX="15" refY="8" orient="auto" markerUnits="userSpaceOnUse"><path d="M1 1 L15 8 L1 15 Z" fill="white" stroke="#222" stroke-width="1.3"/></marker>',
        '<marker id="composition" markerWidth="17" markerHeight="12" refX="1" refY="6" orient="auto" markerUnits="userSpaceOnUse"><path d="M1 6 L9 1 L17 6 L9 11 Z" fill="#222" stroke="#222"/></marker>',
        '<marker id="aggregation" markerWidth="17" markerHeight="12" refX="1" refY="6" orient="auto" markerUnits="userSpaceOnUse"><path d="M1 6 L9 1 L17 6 L9 11 Z" fill="white" stroke="#222" stroke-width="1.3"/></marker>',
        '</defs>']
    drawn=set(); displayed=set(); nodes={}; routes=[]
    # One panel per row. Remove only empty vertical bands; text and node
    # dimensions retain their original size, with no anisotropic scaling.
    layouts=[(5,5,5,[(125,215,35),(255,325,35),(365,435,30)]),
             (570,5,445,[(125,205,35),(278,325,20),(383,435,25)]),
             (5,580,915,[]),(570,580,1400,[])]
    panel_index=-1
    def point(x,y):
        ox,oy,top,bands=layouts[panel_index]
        removed=sum(min(max(y-lo,0),hi-lo)*(1-new/(hi-lo)) for lo,hi,new in bands)
        return x-ox+5,y-oy+top-removed
    def label(x,y,value,size=17,bold=False,italic=False,anchor='middle'):
        x,y=point(x,y)
        parts.append(f'<text x="{x}" y="{y}" text-anchor="{anchor}" font-family="Arial" font-size="{size}" font-weight="{"bold" if bold else "normal"}" font-style="{"italic" if italic else "normal"}" fill="#111">{escape(value)}</text>')
    def panel(title,x,y,w,h):
        nonlocal panel_index
        panel_index+=1
        xx,yy=point(x,y); _,bottom=point(x,y+h)
        parts.append(f'<rect x="{xx}" y="{yy}" width="{w}" height="{bottom-yy}" fill="none" stroke="#bbb"/>')
        label(x+12,y+25,title,19,True,anchor='start')
    def group(name,x,y,w,h):
        tab=min(len(name)*10+20,w-15)
        xx,yy=point(x,y); _,bottom=point(x,y+h)
        parts.append(f'<path d="M{xx},{yy} h{tab} l8,20 H{xx+w} V{bottom} H{xx} Z" fill="white" stroke="#444" stroke-width="1.2"/>')
        label(x+7,y+16,name,17,True,anchor='start')
    def node(key,name,x,y,w=150):
        kind,title=declarations[name]; interface=kind=='interface'; h=58 if interface else 40
        xx,yy=point(x,y)
        assert abs(point(x,y+h)[1]-yy-h)<.001,(name,'vertical band intersects a node')
        parts.append(f'<rect x="{xx}" y="{yy}" width="{w}" height="{h}" fill="white" stroke="#222" stroke-width="1.2"/>')
        if interface:
            label(x+w/2,y+23,'«interface»',16,italic=True)
            label(x+w/2,y+46,title,17,italic=True)
        else:
            label(x+w/2,y+26,title,14 if name in ['LookaheadStrategy','GreedyUtilityStrategy'] else 17,italic=kind=='abstract class')
        nodes[key]=(name,(xx,yy,xx+w,yy+h)); displayed.add(name)
    def link(a,b,points,nums=()):
        aa=nodes[a][0];bb=nodes[b][0]; rel=relations[aa,bb]
        assert (aa,bb) not in drawn,(aa,bb)
        drawn.add((aa,bb)); points=[point(x,y) for x,y in points]; routes.append((a,b,points))
        # Dots in quoted cardinalities are not dashed-line syntax.
        syntax=re.sub(r'"[^\"]*"','',rel)
        syntax=re.sub(r'(?<=[.-])(up|down|left|right)(?=[.-])','',syntax)
        extra=' stroke-dasharray="6 5"' if '.' in syntax else ''
        if '*' in syntax: extra+=' marker-start="url(#composition)"'
        elif 'o' in syntax: extra+=' marker-start="url(#aggregation)"'
        if '|>' in syntax: extra+=' marker-end="url(#inheritance)"'
        elif '>' in syntax: extra+=' marker-end="url(#association)"'
        d=' '.join(('M' if i==0 else 'L')+f'{x},{y}' for i,(x,y) in enumerate(points))
        parts.append(f'<path d="{d}" fill="none" stroke="#222" stroke-width="1.3"{extra} data-source="{aa}" data-target="{bb}"/>')
        actual=re.findall(r'"([^\"]*)"',rel)
        assert len(actual)==len(nums),(aa,bb,actual,nums)
        for value,(x,y) in zip(actual,nums): label(x,y,value,16)
    # A: ownership stays inside Duel; three parallel external contracts below.
    panel('a) Điều phối và thành phần của duel',5,5,535,550)
    group('Duel',15,48,515,330); group('Domain',15,435,515,95)
    node('as','DuelSession',30,85,145); node('ae','DuelEngine',330,85,160)
    node('ac','DuelContext',305,215,160)
    node('at','TurnManager',215,325,145); node('ar','ChainResolver',385,325,135)
    node('ap','IPlayerController',25,465,155); node('ai','IDuelEngine',205,465,145); node('ak','ICardCatalog',375,465,145)
    link('ae','ac',[(410,125),(410,215)],[(425,157),(425,205)])
    link('ac','at',[(340,255),(340,290),(287,290),(287,325)],[(325,280),(272,318)])
    link('ac','ar',[(435,255),(435,290),(452,290),(452,325)],[(451,280),(468,318)])
    link('as','ap',[(95,125),(95,465)],[(80,155),(110,455)])
    link('as','ai',[(175,105),(187,105),(187,420),(245,420),(245,465)])
    link('ae','ai',[(330,105),(200,105),(200,405),(292,405),(292,465)])
    link('ae','ak',[(490,105),(525,105),(525,405),(450,405),(450,465)])
    # B: state and command hierarchies occupy independent columns.
    panel('b) Phase, command và quyết định',570,5,545,550)
    group('Duel',580,48,525,360); group('Domain',580,435,525,95)
    node('bt','TurnManager',595,85,170); node('bp','IPhaseState',595,220,170)
    node('bd','DrawPhaseState',595,340,170)
    node('bc','PassPriorityCommand',835,85,250); node('bb','DuelCommandBase',835,205,250)
    node('be','IExecutableCommand',835,325,250)
    node('br','DecisionRequest',595,465,170); node('bi','IDuelCommand',835,465,250)
    link('bt','bp',[(680,125),(680,220)],[(664,155),(664,210)])
    link('bd','bp',[(680,340),(680,278)])
    link('bc','bb',[(960,125),(960,205)])
    link('bb','be',[(960,245),(960,325)])
    link('be','bi',[(960,383),(960,465)])
    link('br','bi',[(765,485),(835,485)],[(780,470),(810,511)])
    # C: no class-to-class link crosses another interface or realization.
    panel('c) Bộ điều khiển và chiến lược AI',5,580,535,465)
    group('AI',15,625,515,100); group('Domain',15,770,515,250)
    node('ca','AIController',25,660,145); node('cg','GreedyUtilityStrategy',204,660,170)
    node('cl','LookaheadStrategy',379,660,145)
    node('cp','IPlayerController',30,810,165); node('cs','IAIStrategy',310,810,180)
    node('cr','DecisionRequest',310,950,180)
    link('ca','cp',[(112,700),(112,810)])
    link('ca','cs',[(170,680),(199,680),(199,840),(310,840)])
    link('cg','cs',[(300,700),(300,753),(350,753),(350,810)])
    link('cl','cs',[(450,700),(450,810)])
    link('cs','cr',[(400,868),(400,950)])
    # D: adapter contracts are separate from the data composition relationship.
    panel('d) Catalog, mạng và dữ liệu duel',570,580,545,555)
    group('Cards',580,680,170,95); group('Online',765,625,185,180)
    group('Infrastructure',960,680,145,125); group('Domain',580,850,525,265)
    node('dc','CardCatalog',590,720,150); node('dh','OnlineHostSession',772,660,170)
    node('dp','PeerLink',785,755,145); node('dt','TcpTransport',967,735,130)
    node('di','ICardCatalog',590,885,150); node('dx','ITransport',925,885,170)
    node('ds','DuelState',780,968,125)
    node('dn','Chain',976,968,110)
    node('dk','CardInstance',600,968,122)
    node('dj','ChainLink',976,1060,110)
    node('dz','Zone',600,1060,122)
    node('du','Player',780,1060,125)
    link('dh','dp',[(857,700),(857,755)])
    link('dp','dx',[(857,795),(857,830),(975,830),(975,885)])
    link('dt','dx',[(1032,775),(1032,885)])
    link('dc','di',[(665,760),(665,885)])
    link('ds','dn',[(905,988),(976,988)],[(921,980),(962,980)])
    link('ds','dk',[(780,988),(722,988)],[(766,980),(738,980)])
    link('ds','du',[(842,1008),(842,1060)],[(826,1026),(826,1053)])
    link('du','dz',[(780,1080),(722,1080)],[(766,1072),(738,1072)])
    link('dn','dj',[(1031,1008),(1031,1060)])
    assert drawn==set(relations),(drawn^set(relations))
    assert displayed==set(declarations),displayed^set(declarations)
    # Verify every routed segment avoids every unrelated class rectangle.
    for a,b,points in routes:
        for key,(_,r) in nodes.items():
            if key in (a,b): continue
            x0,y0,x1,y1=r
            for (x,y),(xx,yy) in zip(points,points[1:]):
                hit=(x==xx and x0<x<x1 and max(min(y,yy),y0)<min(max(y,yy),y1)) or (y==yy and y0<y<y1 and max(min(x,xx),x0)<min(max(x,xx),x1))
                assert not hit,(a,b,'crosses',key)
    parts.append('<text x="280" y="1985" text-anchor="middle" font-family="Arial" font-size="12">Tên lớp lặp lại ở các nhóm chỉ cùng một lớp; giữ nguyên ký hiệu quan hệ UML.</text>')
    parts.append('</svg>')
    return ''.join(parts),{'nodes':len(displayed),'relations':len(drawn),'panels':4,'unrelated_node_intersections':0}


svg, stats = routed_class_svg((here/'c3-class-tong.puml').read_text(encoding='utf8'))
print(stats)
for part,y,h in [('',0,2010),('-a',0,430),('-b',440,460),('-c',910,475),('-d',1395,565)]:
    path=here/f'c3-class-tong{part}.svg'
    path.write_text(re.sub(r'<svg\b[^>]*>',f'<svg xmlns="http://www.w3.org/2000/svg" width="560" height="{h}" viewBox="0 {y} 560 {h}">',svg,count=1),encoding='utf8')
    subprocess.run(['C:/msys64/ucrt64/bin/rsvg-convert.exe','-f','pdf','-o',str(path.with_suffix('.pdf')),str(path)],check=True)