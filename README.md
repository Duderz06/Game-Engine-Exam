# Game-Engine-Exam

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





singleton

used for 

* keeping track of wave an changing its UI
* how many enemies to spawn and adding more each wave
* enemy speed and speeding up each wave
* time between spawning enemies

i thought it would be good for this as it takes them between scenes, keeping the changes and affecting the actual game. if it was not a singleton then it would only add them once and then on scene transition it would reset back to its original form, keeping nothing from the old version. this way it can keep reloading the same scene with the changed variables.



factory

used for

* spawning in the enemies

this is pretty much perfect for a factory. it instantiates a bunch of things and that is what a factory is meant to do.



object pooling

used for

* player bullets

this made a lot of sense for object pooling as the player should be shooting a lot. having it use object pooling would help with performance, if the game was performance heavy, but it is not. using object pooling saves it from instantiating a new bullet each time and then destroying every bullet, saving on garbage collection.



plugin

used for

* sorting variables in the inspector

just used to help me organize myself better in the inspector. if you have seen some of my other scripts you will know that it gets messy. i plan on using this plugin for my other games now that i know it exists to help organize the spaghetti in the inspector.



observer

used for

* knowing when an enemy died and to change scene when they are all dead

using an observer is a lot better than just checking each frame if an enemy is dead. it works perfectly for that as it just notifies the observer when they die. 



dirty flag

* to wait until all bullets have spawned to shoot
* to add a cooldown to shooting





in the last lecture it was said that state would only be on theoretical and not to be added but it seems like you want it here

dont really know what to do

i guess the move left and move right on the enemies is the only thing that would really count but idk

