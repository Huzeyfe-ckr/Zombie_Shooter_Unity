# Zombie Shooter

**Règle :** tue 20 zombies avant qu'ils ne te touchent 3 fois.

## Touches
- **Z Q S D** : se déplacer (W A S D sur un clavier QWERTY)
- **Espace** : sauter
- **R** : recommencer
- Le personnage tire tout seul, droit devant lui.

## Fin de partie
- **VICTOIRE** quand le compteur atteint 20 zombies tués.
- **PERDU** quand il ne reste plus de vies.
Le message s'affiche au milieu de l'écran et le jeu se fige. Appuie sur R pour rejouer.

## Organisation
- Scène : `Assets/Scenes/SampleScene.unity`
- Scripts : `Assets/ZombieRunner/Scripts/`, qui contient `Joueur`, `Balle`, `Zombie`, `GenerateurDeZombies` et `GameManager`
- Prefabs créés pendant le jeu : `Assets/ZombieRunner/Prefabs/`, qui contient `Balle` et `Zombie`

## Crédits
Modèles 3D : Kenney, « Animated Characters Survivors » (licence CC0), dans `Assets/ZombieRunner/Modeles/`.
