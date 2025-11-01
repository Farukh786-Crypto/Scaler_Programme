Dog dog = new Dog();
dog.Introduced();

Console.ReadKey();

class Dog
{
    string name = string.Empty;
    string breed = string.Empty;

    private int age=0; // not direct outside access

    // constructor
    public Dog()
    {
        Console.WriteLine("Making a dog project");
    }
    // parameterize constructor
    public Dog(string n,int a,string b)
    {
        Console.WriteLine("making a dog object - Parameterized constructor");
        this.name = n;
        this.breed = b;
        this.age = a;
    }
    // Functions called here
    public void Introduced()
    {
        Console.WriteLine($"Hii I am {this.name}");
        if(this.age>10)
        {
            Console.WriteLine($"I am {this.age} Years Old");
        }
    }
    // if you want to read private variable data then used get and set method

    // getter : get value
    int GetAge()
    {
        return this.age;
    }

    // setter  : set value
    void SetAge(int age)
    {
        if(age>0)
        {
            this.age = age;
        }
    }
}