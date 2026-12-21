#!/bin/bash
cd D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad; E="D:/StudyMaterials/OOP/FinalTermProject/Report/Báo cáo/evidence/perf"
DLL=D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad/gds-wt-balance/src/GoatDuel.Console/bin/Release/net10.0/GoatDuel.Console.dll
DATA=D:/StudyMaterials/OOP/FinalTermProject/Goat-Duel-Simulator/data
echo "run,wall_ms,started_at,cpu_load_before_pct" > "$E/startup.csv"
for i in 1 2 3 4 5; do
 L=$(powershell -c "(Get-CimInstance Win32_Processor).LoadPercentage")
 s=$(date +%s%N); st=$(date -Iseconds)
 dotnet $DLL --data $DATA --user D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad/user_perf --list-decks > "$E/startup-$i.log" 2>&1
 e=$(date +%s%N); echo "$i,$(( (e-s)/1000000 )),$st,$L" >> "$E/startup.csv"
done
for pair in "easy easy 10" "easy medium 4" "medium easy 4" "medium medium 4" "medium hard 4" "hard medium 4" "hard hard 4" "easy hard 4" "hard easy 4"; do
 set -- $pair
 python tools/runner.py "P_$1-$2" $1 $2 goat_beatdown goat_control 2000 $3 "$E/run-$1-$2.log" "$E/measurements.csv" D:/Users/hieudt/Temp/claude/s/191218753678/scratchpad/user_perf
done
echo PERFDONE
