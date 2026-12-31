from pathlib import Path
import hashlib, json, re, struct, zipfile
r=Path(__file__).resolve().parents[1]
p=r/"KeyboundPilot"
out=p/"bin/Release"
m=json.loads((out/"KeyboundPilot.json").read_text(encoding="utf-8-sig"))
assert m["Author"]=="Roxyz0501" and m["AssemblyVersion"]=="1.0.17.11"
source=json.loads((p/"KeyboundPilot.json").read_text(encoding="utf-8-sig"))
for key in ("InternalName","AssemblyVersion","Punchline","Description"):
    assert source[key]==m[key],key
assert " / " in m["Punchline"] and "\n" not in m["Punchline"]
ja,en=m["Description"].split("\n\n")
for section,headers in [(ja,("できること　","主な操作　","主なコマンド　")),(en,("Features — ","How to use — ","Commands — "))]:
    lines=section.splitlines()
    assert len(lines)==3 and all(line.startswith(header) for line,header in zip(lines,headers))
    assert lines[2].count("/keyboundpilot")==2 and "/keyboundpilot stop" in lines[2]
assert m["RepoUrl"]=="https://github.com/Roxyz0501/KeyboundPilot"
assert m["IconUrl"]=="https://raw.githubusercontent.com/Roxyz0501/KeyboundPilot/main/KeyboundPilot/images/icon.png"
loc=(p/"Loc.cs").read_text(encoding="utf-8")
rows=re.findall(r'^        \["([^"\n]+)"\] = (\[.*\]),$',loc,re.M)
assert len(rows)==192
for key,value in rows:
    values=json.loads(value)
    assert len(values)==7 and all(values),key
templates=r.parent/"templates/Dalamud"
for name in ("StandardPluginCommands.cs","StandardPluginInfo.cs","StandardPluginTabs.cs"):
    assert (p/name).is_file(),name
    if templates.exists():assert (p/name).read_bytes()==(templates/name).read_bytes(),name
icon=(p/"images/icon.png").read_bytes()
assert icon[:8]==b"\x89PNG\r\n\x1a\n" and struct.unpack(">II",icon[16:24])==(512,512)
a=r/"artifacts";a.mkdir(exist_ok=True)
z=a/("KeyboundPilot-"+m["AssemblyVersion"]+".zip")
files={out/"KeyboundPilot.dll":"KeyboundPilot.dll",out/"KeyboundPilot.json":"KeyboundPilot.json",out/"KeyboundPilot.deps.json":"KeyboundPilot.deps.json",r/"LICENSE":"LICENSE",r/"NOTICE":"NOTICE",r/"README.md":"README.md",r/"VALIDATION.md":"VALIDATION.md",p/"images/icon.png":"images/icon.png"}
with zipfile.ZipFile(z,"w",zipfile.ZIP_DEFLATED) as archive:
    for file,name in files.items():archive.write(file,name)
with zipfile.ZipFile(z) as archive:
    assert archive.testzip() is None
    assert json.loads(archive.read("KeyboundPilot.json"))==m
    assert archive.read("KeyboundPilot.dll")==files.keys().__iter__().__next__().read_bytes()
digest=hashlib.sha256(z.read_bytes()).hexdigest()
(a/(z.name+".sha256")).write_text(digest+"  "+z.name+"\n",encoding="utf-8")
metadata={"version":m["AssemblyVersion"],"asset":z.name,"bytes":z.stat().st_size,"sha256":digest,"RepoUrl":m["RepoUrl"],"IconUrl":m["IconUrl"],"prerelease":True,"live_game_verified":False,"tests":748,"localization_keys":len(rows),"languages":7}
(r/"release-metadata.json").write_text(json.dumps(metadata,indent=2)+"\n",encoding="utf-8")
print(json.dumps(metadata))
