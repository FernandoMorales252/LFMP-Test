using LFMP.Temperatura;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFMP.Manipulador.XUnit
{
    public class ManipulatorTest
    {
        [Fact]
        public void ReverseStringReturnCorrect()
        {
            //Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "hello";
            string expected = "olleh";
            //Act
            string result = stringManipulator.ReverseString(input);
            //Assert
            Assert.Equal(expected, result);

        }

        [Fact]
        public void RemoveEspacesReturnCorrect()
        {
            //Arrange
            StringManipulator stringManipulator = new StringManipulator();
            string input = "h e l l o";
            string expected = "hello";
            //Act
            string result = stringManipulator.RemoveEspaces(input);
            //Assert
            Assert.Equal(expected, result);

        }



    }
}
