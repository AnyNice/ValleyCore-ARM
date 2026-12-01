import json
p = '/path/to/valleycore-arm/game/Mods/AutoLoadGame/config.json'
c = json.load(open(p))
c['LoadIntoMultiplayer'] = True
c['ForgetLastFileOnTitle'] = False
json.dump(c, open(p, 'w'), indent=2)
print(json.load(open(p)))
