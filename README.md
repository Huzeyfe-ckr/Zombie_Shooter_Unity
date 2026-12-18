# Zombie Shooter

Jeu de tir à la première personne réalisé avec **Unity 6** (6000.6.8f1).

![Vue en jeu](docs/images/gameplay.png)

## Le projet

L'idée était de faire un petit jeu de survie : le joueur est sur une carte avec des collines, des cabanes et des arbres. Des zombies apparaissent en continu et lui foncent dessus. Le but est d'en **tuer 30 avant de se faire toucher 5 fois**.

Pour lancer le jeu : ouvrir le dossier dans Unity Hub, ouvrir la scène `Assets/Scenes/SampleScene.unity`, puis cliquer sur **Play**.

**Touches :** souris pour viser, clic gauche pour tirer, Z Q S D pour se déplacer, Shift pour courir, Espace pour sauter, 1 / 2 / 3 ou la molette pour changer d'arme, G pour lancer une grenade, R pour recommencer.

## Ce que j'ai réussi

- **Déplacements à la première personne** : marche, course, saut et caméra à la souris (nouvel Input System).
- **3 armes** qui se comportent différemment :
  - le pistolet, précis, aux munitions infinies ;
  - la mitraillette, rapide mais moins précise ;
  - le fusil à pompe, qui tire 7 plombs à la fois.
- **Grenades** qui rebondissent puis explosent.
- **4 types de zombies** avec un seul script (`Zombie.cs`), seuls les réglages changent :

  ![Les 4 types de zombies](docs/images/zombies.png)

  *De gauche à droite :*
  - le zombie normal ;
  - le coureur, rapide et fragile ;
  - le gros zombie, lent et résistant ;
  - l'exploseur, qui explose à sa mort.
- **Déplacement des zombies avec le NavMesh** : ils contournent les cabanes, les arbres et les barils.
- **Barils explosifs** qui explosent en chaîne et tuent les zombies autour.
- **Loots** lâchés par les zombies : trousse de soin, munitions, grenades.
- **Interface** : barre de vie du joueur, barres de vie au-dessus des zombies, compteur de zombies tués, écran de victoire ou de défaite.
- **Décor** : terrain avec collines, modèles 3D gratuits de Kenney, animations de course des personnages.
- **Sons** : tirs, explosions, grognements des zombies, vent en fond.

![Vue d'ensemble de la carte](docs/images/carte.png)

## Ce qui n'a pas marché ou n'est pas fini

- **Taille des modèles** : au début, les personnages importés de Kenney sont apparus géants dans la scène. Il a fallu revoir leur échelle.
- **Lueur de l'exploseur** : je voulais que le zombie explosif brille. Unity retire tout seul l'émission du matériau `ZombieExplosif.mat` à l'ouverture du projet, donc il est seulement vert vif.
- **Animations limitées** : il n'y a que les animations « repos » et « course ». Pas d'animation d'attaque ni de mort : à leur mort, les zombies sont remplacés par un effet de morceaux qui volent.
- **Pas de rechargement** : les munitions se récupèrent seulement avec les caisses lâchées par les zombies, il n'y a pas de touche pour recharger.
- **Pas de menu** : le jeu démarre directement, sans menu principal, et ne garde pas de meilleur score.
- **Une seule carte**, et pas de vagues avec une difficulté qui monte par paliers : les zombies apparaissent juste de plus en plus souvent.

## Organisation du projet

- Scripts : `Assets/ZombieRunner/Scripts/`
  - `Joueur` : déplacements et caméra ;
  - `Armes` : tir et grenades ;
  - `Zombie` et `GenerateurDeZombies` : les zombies et leur apparition ;
  - `GameManager` : vies, score, fin de partie ;
  - `Balle`, `Grenade`, `Explosion`, `BarilExplosif`, `Loot`.
- Prefabs : `Assets/ZombieRunner/Prefabs/`
- Sons : `Assets/ZombieRunner/Sons/`
- Modèles 3D : `Assets/ZombieRunner/Modeles/` et `Assets/ZombieRunner/Decor/`

## Crédits

Modèles 3D : Kenney, licence CC0 (« Animated Characters Survivors » et « Survival Kit »).
