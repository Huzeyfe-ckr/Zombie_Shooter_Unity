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
- **Gros zombies** (plus grands, peau différente) : plus lents, mais il faut **8 balles** et ils retirent **2 vies**.
- **Trousses de soin** (cubes blancs à croix rouge, qui tournent) : une apparaît toutes les 15 s. Marche dessus pour gagner une vie (5 au maximum). Elles disparaissent au bout de 20 s.
- La carte a des collines et des creux, des **cabanes**, des arbres, des rochers, des tentes, des tonneaux et des caisses. Tu peux t'abriter derrière : les balles et les zombies ne passent pas au travers. Les zombies contournent les obstacles pour venir vers toi (NavMesh).
- **Barres de vie** : la tienne est en bas à gauche (verte quand elle est pleine, rouge quand il te reste peu de vies). Celle d'un zombie apparaît au-dessus de sa tête dès qu'il est touché.
- Quand un zombie te touche, l'écran devient rouge et tu perds une vie. Quand tu te soignes, il devient vert.
- Le jeu a des sons (tir, impact, mort des zombies, dégâts, soin), et les zombies explosent en morceaux quand ils meurent.

## Fin de partie
- **VICTOIRE** quand le compteur atteint 20 zombies tués.
- **PERDU** quand il ne reste plus de vies.
Le message s'affiche au milieu de l'écran et le jeu se fige. Appuie sur R pour rejouer.

## Organisation
- Scène : `Assets/Scenes/SampleScene.unity`
- Scripts : `Assets/ZombieRunner/Scripts/`, qui contient `Joueur`, `Balle`, `Zombie`, `GenerateurDeZombies`, `Soin` et `GameManager`
- Prefabs : `Assets/ZombieRunner/Prefabs/`. `Balle`, `Zombie`, `GrosZombie`, `Soin` et `EffetMort` sont créés pendant la partie, et `Cabane` sert de décor.
- Décor : l'objet `Obstacles` dans la scène. Les modèles sont dans `Assets/ZombieRunner/Decor/`.
- NavMesh : l'objet `NavMesh` dans la scène (composant NavMeshSurface). Si tu déplaces des obstacles, clique sur **Bake** pour recalculer les chemins des zombies.
- Sons : `Assets/ZombieRunner/Sons/` (fabriqués pour le projet)
- Terrain (collines, textures) : `Assets/ZombieRunner/Terrain/`. On peut le modifier avec les outils Terrain de Unity.

## Crédits
Modèles 3D : Kenney (licence CC0).
- « Animated Characters Survivors », dans `Assets/ZombieRunner/Modeles/`
- « Survival Kit », dans `Assets/ZombieRunner/Decor/`
