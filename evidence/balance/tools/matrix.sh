#!/bin/bash
# two worker queues run in parallel; each cell = one process with N duels, seed base fixed
cd D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad
E="D:/StudyMaterials/OOP/FinalTermProject/Report/Báo cáo/evidence/balance"
run(){ python tools/runner.py "$1" $2 $3 goat_beatdown goat_control $4 $5 "$E/run-$1.log" "$E/results.csv" D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad/user_$6; }
q1(){ run MH_medium-hard medium hard 2000 6 q1; run HM_hard-medium hard medium 2000 6 q1; run MM_medium-medium medium medium 2000 8 q1; run EE_easy-easy easy easy 2000 30 q1; run HH_hard-hard hard hard 2000 3 q1; }
q2(){ run EM_easy-medium easy medium 2000 8 q2; run ME_medium-easy medium easy 2000 8 q2; run EH_easy-hard easy hard 2000 6 q2; run HE_hard-easy hard easy 2000 6 q2; }
q1 & q2 & wait
echo ALLDONE
