---
disable-model-invocation: true
name: hs-fujiang-aboutsecurity-skills-hackseek-extra-seagull-game-redteam-references-ring3-ace-ctf
description: "Ring3 ACE-style CTF Checklist｜# Ring3 ACE-style CTF Checklist"
metadata:
  tags: "ring3,ace-style,ctf,checklist,fujiang,aboutsecurity,skills,hackseek-extra,seagull-game-redteam,references,ring3-ace-ctf,md"
  category: "fujiang"
---

# Ring3 ACE-style CTF Checklist

From local ACE CTF reverse notes:

- Tools: x64dbg, IDA/Ghidra, CE, MinHook/Detours, pymem
- Anti-debug: IsDebuggerPresent, NtQueryInformationProcess, RDTSC, TLS callbacks
- Patch/hook return values for lab reverse continuity
- Locate combat/packet/coordinate logic via CE access tracing + stack walk
- Prefer reversible lab patches and complete scripts
