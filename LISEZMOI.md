# Zombie Shooter

**Règle :** tue 30 zombies avant qu'ils ne te touchent 5 fois.

## Touches
- **Souris** : regarder et viser (vue à la première personne)
- **Clic gauche** (ou **F**) : tirer. On peut maintenir pour tirer en continu.
- **1 / 2 / 3** (touches au-dessus des lettres) ou **molette** : changer d'arme
- **G** : lancer une grenade
- **Z Q S D** : se déplacer (W A S D sur un clavier QWERTY)
- **Shift** : courir
- **Espace** : sauter
- **R** : recommencer

## Les armes
L'arme choisie et ses munitions sont affichées en bas à droite.

| Arme | Cadence | Munitions | Particularité |
|---|---|---|---|
| 1. Pistolet | moyenne | infinies | précis |
| 2. Mitraillette | très rapide | 90 au départ | moins précise |
| 3. Fusil à pompe | lente | 16 au départ | 7 plombs à la fois, très fort de près |

- **Grenades** (3 au départ) : elles rebondissent et explosent au bout de 2,5 s.
- Quand une arme n'a plus de munitions, elle fait « clic ».

## Les zombies
Ils sortent des cercles violets, de plus en plus souvent, et contournent les obstacles (NavMesh).
- **Zombie** : normal, il meurt en 3 balles.
- **Coureur** (teinte rouge) : 2 fois plus rapide, mais fragile (2 balles).
- **Gros zombie** : lent, il faut 10 balles et il retire 2 vies. Il lâche souvent un objet.
- **Exploseur** (vert brillant) : quand il meurt ou qu'il te touche, il **explose**. Tue-le de loin, son explosion tue les zombies autour !

Une barre de vie apparaît au-dessus d'un zombie dès qu'il est touché. Les zombies grognent quand ils approchent.

## Loots et barils
- Les zombies tués lâchent parfois un objet qui tourne sur lui-même. Marche dessus pour le ramasser (il disparaît au bout de 20 s) :
  - **Trousse de soin** (blanche à croix rouge) : +1 vie (5 au maximum). Il en apparaît aussi une toutes les 20 s.
  - **Caisse de munitions** (verte avec des balles) : recharge la mitraillette et le fusil à pompe.
  - **Caisse de grenades** : +2 grenades.
- **Barils rouges** : tire dessus ou lance une grenade, ils explosent. L'explosion tue les zombies proches et fait exploser les barils voisins. Attention, elle te fait perdre une vie si tu es trop près.

## Fin de partie
- **VICTOIRE** quand le compteur atteint 30 zombies tués.
- **PERDU** quand il ne reste plus de vies.

Le message s'affiche au milieu de l'écran et le jeu se fige. Appuie sur R pour rejouer.

## Organisation
- Scène : `Assets/Scenes/SampleScene.unity`
- Scripts : `Assets/ZombieRunner/Scripts/`
  - `Joueur` : déplacement, saut, caméra
  - `Armes` : changement d'arme, tir, grenades
  - `Balle`, `Grenade`, `Explosion`, `BarilExplosif`
  - `Zombie` : sert pour tous les types de zombies, seuls les réglages changent
  - `GenerateurDeZombies`, `Loot`, `GameManager`
- Prefabs : `Assets/ZombieRunner/Prefabs/`
  - Créés pendant la partie : `Balle`, `Grenade`, `Explosion`, `Zombie`, `Coureur`, `GrosZombie`, `Exploseur`, `LootSoin`, `LootMunitions`, `LootGrenades`, `EffetMort`.
  - `BarilExplosif` et `Cabane` sont posés dans la scène.
- Les armes sont des objets de la scène : `Joueur > Main Camera > SupportArmes`.
- Décor : les objets `Obstacles` et `BarilsExplosifs` dans la scène. Les modèles sont dans `Assets/ZombieRunner/Decor/`.
- NavMesh : l'objet `NavMesh` dans la scène (composant NavMeshSurface). Si tu déplaces des obstacles, clique sur **Bake** pour recalculer les chemins des zombies. Les barils ont un NavMeshObstacle : les zombies les contournent, et le passage se libère quand ils explosent.
- Sons : `Assets/ZombieRunner/Sons/`. Ils ont été synthétisés pour le projet : tirs des 3 armes, explosion, grognements, vent en fond, etc.
- Terrain (collines, textures) : `Assets/ZombieRunner/Terrain/`

## Crédits
Modèles 3D : Kenney (licence CC0).
- « Animated Characters Survivors », dans `Assets/ZombieRunner/Modeles/`
- « Survival Kit », dans `Assets/ZombieRunner/Decor/`
