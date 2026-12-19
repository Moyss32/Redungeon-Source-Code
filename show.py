import re,sys
methods=open('work/il.txt',encoding='utf8').read().split('## ')[1:]
for method in methods:
 name=method.split(' ')[0]
 if re.search(sys.argv[1],name):
  print(name)
  for line in method.splitlines()[1:]:
   if re.search(sys.argv[2] if len(sys.argv)>2 else 'call|newobj|ldstr',line):print(re.sub(r'IL_....: |Microsoft.Xna.Framework.|Knighter.|System\.|Graphics\.', '',line))
