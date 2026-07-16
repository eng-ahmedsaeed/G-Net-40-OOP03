/*
 Part 01 : Theoretical Questions

Q1 : Identify the type of relationship in each scenario below (Inheritance, Association, Aggregation, Composition, or Dependency):

a) A University has Departments. If the university is closed, the departments no longer exist.
    //Composition
b) A Driver uses a Car. The driver does not own the car.
    //Association
c) A Dog is an Animal.
    //inheritance
d) A Team has Players. If the team is deleted, the players still exist.
    //Aggregation
e) A method receives a Logger as a parameter and calls it inside the method only.
    //Dependency
Q2 : Answer the following questions about access modifiers and sealed:

a) A parent class has a protected field. Can a child class in a different assembly access it? What about through an object instance from outside?
    //Yes the child could acess it from a different assembly as protected work like public in case of inheritance , no it cannot as protected act as private in case of acess or instentaition a object form class
b) What is the difference between protected internal and private protected?
    /in case of no inheritanse the private protected act like the private so the field or method could not vbe accessed out side the class , while the protected internal behaves like the internal  at which these field couldnot be access out side the assmebly 
    /in case of inheritance protected internal allow accesing the field in same assembly or derived classes in different assemblies  ,meanwhile private protected allows access only to derived classes within the same assembly
c) What does the sealed keyword do when applied to a class? What about when applied to a method?
    /when its applied to class it prevent other classes from inherate from it ,while in method it prevents the coming chained inheritance from overriding it 
d) Can you create an object from a sealed class using new? Why or why not?
    / yes i can the sealed class is similar to normal class ecept it prventes being inheritade by other classes

 */
