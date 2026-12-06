namespace API.CustomExceptions
{
    
    // kun perimme Exception--luokan, voimme heittää tämän custom poikkeuksen servicesta controllerille tarvittaessa
    public class WorkoutCreationException : Exception
    {

        // perus ctor ilman parametrejä
        public WorkoutCreationException() { }

        // ctor, jolle voi antaa tarkemman viestin parametrina
        public WorkoutCreationException(string message)
            : base(message) { }
    }
}