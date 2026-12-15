#!/usr/bin/env bash
# Użycie: uzupełnij pliki rundy/runda-N.md, a potem po kolei: ./commity.sh 1  (2, 3, 4, 5, powtorka)
set -e
case "$1" in
  1|2|3|4|5) git add "rundy/runda-$1.md"; git commit -m "Runda $1: prośba i wynik";;
  powtorka)  git add rundy/runda-*-powtorka.md; git commit -m "Powtórka rundy bez zmian w prośbie";;
  *) echo "Podaj 1-5 lub powtorka"; exit 1;;
esac
