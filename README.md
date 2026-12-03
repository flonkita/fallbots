# 🤖 FallBots — Scripts C# (Unity)

> ⚠️ *Note : Ce dépôt contient volontairement uniquement les scripts C# (`Assets/Scripts`) afin de présenter l'architecture et la logique du projet sans alourdir le repository avec les assets graphiques et packages Unity.*

## 🎮 À propos du projet
**FallBots** est un jeu de plateforme 3D solo développé sous Unity dans le cadre de mon Master à Sup de Vinci. Inspiré de *Fall Guys* et des parcours type *Takeshi's Castle*, il propose un format **Time Trial** nerveux où précision et réflexes sont clés pour survivre au parcours d'obstacles et atteindre la ligne d'arrivée le plus vite possible.

## 🛠️ Architecture & Stack technique
* **Langage & Paradigme :** C# avec une architecture **Component-Based** (scripts modulaires et réutilisables).
* **Design Pattern :** Implémentation d'un `GameManager` en **Singleton** pour orchestrer le déroulement des niveaux, les transitions de scènes et la sauvegarde des chronos.
* **Interface (UI) :** Intégration avec **TextMeshPro** pour l'affichage dynamique du chronomètre et des écrans de victoire.

## 🧩 Défis techniques résolus
* **Fiabilisation des collisions (`CharacterController`) :** Le `CharacterController` d'Unity ne détectait pas systématiquement les pièges au sol.  
  *→ Solution :* Mise en place d'une architecture **« Double Collider »** combinant un collider solide pour la physique et un `Trigger` invisible dédié à la détection fiable côté script.
* **Gestion des scènes et de la navigation UI :** Résolution de blocages sur les boutons de transition (*Niveau Suivant*, *Menu*).  
  *→ Solution :* Liaison propre des événements `On Click` vers le `GameManager` et structuration des scènes dans les `Build Settings` d'Unity.
  
## 📸 Aperçu
<img width="702" height="620" alt="Capture d&#39;écran 2026-12-03 171545" src="https://github.com/user-attachments/assets/93ec68b5-60f8-405c-bb83-071aa3ca6e08" />
