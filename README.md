# Game-Engine-Exam



controls are 

A for left

D for right

space for shoot



code reused from stuff

all made in a test scene to copy over to this to get a base for each thing done

all added in the first commit after starting exam

these include -

Singleton Base

Singleton Base Testing

Examples - for plugin

Observer

Observer Teller

Object Pooler Instantiate

Factory

Spawner

Dirty Flag



stuff i forgot to add in the first commit

Top Down Player Movement

changed to only change x position



plugin from

https://assetstore.unity.com/packages/tools/gui/editorattributes-269285



sprites from spriters resource

https://www.spriters-resource.com/arcade/spaceinv/asset/115520/





scene building choices

i started in unity 3d as i know how to use it better than unity 2d

i just started by putting a square in as the player and giving it a script from another project, then making it only move left and right

i then just made an enemy that didn't do anything at the top just to see it

i focused on the more important stuff that is worth marks after that

at the end i went back and added the art, walls, and blockers so the player cannot move out of bounds

space invaders is a very simple game visual wise. there was no need to go create a complex level and make a scene around that

i didn't do stuff like the live bar and score as those would be fairly simple and the game can be played without them





singleton

used for

* keeping track of wave an changing its UI
* how many enemies to spawn and adding more each wave
* enemy speed and speeding up each wave
* time between spawning enemies

i thought it would be good for this as it takes them between scenes, keeping the changes and affecting the actual game. if it was not a singleton then it would only add them once and then on scene transition it would reset back to its original form, keeping nothing from the old version. this way it can keep reloading the same scene with the changed variables.

i did it by having an empty gameobject not get deleted on scene load, and delete other versions if there are any. it then holds variables that other scripts will need and can transfer from scene to scene.



factory

used for

* spawning in the enemies

this is pretty much perfect for a factory. it instantiates a bunch of things and that is what a factory is meant to do.

i did it by having one script hold all of the prefabs and instantiation logic, while another script handles when to spawn them, and does so by telling the factory script to spawn them in.



object pooling

used for

* player bullets

this made a lot of sense for object pooling as the player should be shooting a lot. having it use object pooling would help with performance, if the game was performance heavy, but it is not. using object pooling saves it from instantiating a new bullet each time and then destroying every bullet, saving on garbage collection.

i did it by spawning in bullets on scene start and adding them all to a list. i then made it so when the player shoots it takes one using the index, updates the index to use the next one in the list, move it to the player, and enable it. i used the method where if there are too many it would just take the first one spawned as with the cooldown it is not possible to spam it enough to make them disappear far before they are supposed to, and they can still hit enemies at the max distance away.



plugin

used for

* sorting variables in the inspector

just used to help me organize myself better in the inspector. if you have seen some of my other scripts you will know that it gets messy. i plan on using this plugin for my other games now that i know it exists to help organize the spaghetti in the inspector.

i did this by going into the unity asset store and looking at plugins, installing it and importing it into the project, and the learn from the sample scene exactly how to use it



observer

used for

* knowing when an enemy died and to change scene when they are all dead

using an observer is a lot better than just checking each frame if an enemy is dead. it works perfectly for that as it just notifies the observer when they die.

i did it by having the enemies tell the observer to subscribe them when they spawn in, and alert the observer when they die.



dirty flag

* to wait until all bullets have spawned to shoot
* to add a cooldown to shooting

i did it by having a bool that if true lets the player shoot, and if false they cant shoot.





in the last lecture it was said that state would only be on theoretical and not to be added but it seems like you want it here

dont really know what to do

i guess the move left and move right on the enemies is the only thing that would really count but idk

