# Zombie Shooter

**Règle :** tue 20 zombies avant qu'ils ne te touchent 5 fois.

## Touches
- **Souris** : regarder et viser (vue à la première personne)
- **Clic gauche** (ou **F**) : tirer. On peut maintenir pour tirer en continu.
- **Z Q S D** : se déplacer (W A S D sur un clavier QWERTY)
- **Shift** : courir
- **Espace** : sauter
- **R** : recommencer

## À savoir
- Les zombies sortent des cercles violets et viennent de tous les côtés, de plus en plus souvent.
- Il faut **3 balles** pour tuer un zombie. Il devient rouge et recule à chaque fois qu'il est touché.
- La carte a des collines et des creux : sers-t'en pour prendre de la hauteur.
- Quand un zombie te touche, l'écran devient rouge et tu perds une vie.

## Fin de partie
- **VICTOIRE** quand le compteur atteint 20 zombies tués.
- **PERDU** quand il ne reste plus de vies.
Le message s'affiche au milieu de l'écran et le jeu se fige. Appuie sur R pour rejouer.

## Organisation
- Scène : `Assets/Scenes/SampleScene.unity`
- Scripts : `Assets/ZombieRunner/Scripts/`, qui contient `Joueur`, `Balle`, `Zombie`, `GenerateurDeZombies` et `GameManager`
- Prefabs créés pendant le jeu : `Assets/ZombieRunner/Prefabs/`, qui contient `Balle` et `Zombie`
- Terrain (collines, textures) : `Assets/ZombieRunner/Terrain/`. On peut le modifier avec les outils Terrain de Unity.

## Crédits
Modèles 3D : Kenney, « Animated Characters Survivors » (licence CC0), dans `Assets/ZombieRunner/Modeles/`.
