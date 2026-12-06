namespace API.CustomExceptions
{
    
    // kun perimme Exception--luokan, voimme heittää tämän custom poikkeuksen servicesta controllerille tarvittaessa
    public class WorkoutSetCreationException : Exception
    {

        // perus ctor ilman parametrejä
        public WorkoutSetCreationException() { }

        // ctor, jolle voi antaa tarkemman viestin parametrina
        public WorkoutSetCreationException(string message)
            : base(message) { }
    }
}