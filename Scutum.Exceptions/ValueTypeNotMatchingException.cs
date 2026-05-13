namespace Scutum.Exceptions
{
    [System.Serializable]
    public class ValueTypeNotMatchingException : Exception
    {
        public ValueTypeNotMatchingException() { }
        public ValueTypeNotMatchingException(string valueType, string value) : base(string.Format("Value:{0} is not Matching {1}", value, valueType))
        {

        }
    }
}
