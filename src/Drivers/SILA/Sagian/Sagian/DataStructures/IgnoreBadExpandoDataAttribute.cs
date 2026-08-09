 
using Sagian.TestingFramework;
using System;

namespace Sagian.DataStructures
{
  [Owner("Jason Parkhurst")]
  [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
  public class IgnoreBadExpandoDataAttribute : Attribute
  {
  }
}
