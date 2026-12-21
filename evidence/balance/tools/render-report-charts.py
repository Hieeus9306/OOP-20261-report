"""Rebuild the two report charts from archived evidence; no simulation is run."""
from pathlib import Path
import runpy

root = Path(__file__).resolve().parents[4]
module = runpy.run_path(str(root / 'agent-work/tools/finish_report.py'))
module['charts']()
