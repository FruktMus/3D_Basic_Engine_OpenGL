//To push, first git / commit or stash Then enter message & commit All then:
//Force push commands // git push --force origin master
//Force pull commands // git fetch origin // git reset --hard origin/master
class Program
{
    static void Main()
    {
        Engine engine = new Engine();
        engine.Run();
    } 
}

//plans 
//fix ordering of systems in game loop. Eg have to shutdown renderer before window. maybe have a system manager that manages the systems and their order.


/* TODO:
    textures :(,
    3d assets,
    animations >:(,
    worker threads,
    Transparancy,
    group by shadergroup in renderer
 */