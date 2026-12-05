namespace API.CustomExceptions
{
    
    // kun perimme Exception--luokan, voimme heittää tämän custom poikkeuksen servicesta controllerille tarvittaessa
    public class ExerciseCreationException : Exception
    {

        // perus ctor ilman parametrejä
        public ExerciseCreationException() { }

        // ctor, jolle voi antaa tarkemman viestin parametrina
        public ExerciseCreationException(string message)
            : base(message) { }
    }
}