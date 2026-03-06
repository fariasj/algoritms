// See https://aka.ms/new-console-template for more information
using System.Runtime.ConstrainedExecution;
using static EStrings;

//** Strings **/

//Console.WriteLine(ExamplesStrings.minWindowSubstring());
//Console.WriteLine(ExamplesStrings.findSubstring("barfoothefoobarman", ["foo","bar"]));
// MajorityChecker objChecker = new MajorityChecker([1, 1, 2, 2, 1, 1]);
// Console.WriteLine(objChecker.Query(0, 5, 4));
// Console.WriteLine(objChecker.Query(0, 3, 3));
// Console.WriteLine(objChecker.Query(2, 3, 2));


// Console.WriteLine(ExamplesStrings.minChanges("abcac",  2));
// Console.WriteLine(ExamplesStrings.minChanges("abcdef",  2));
// Console.WriteLine(ExamplesStrings.minChanges("aabbaa",  3));

MedianFinder medianFinder = new MedianFinder();
medianFinder.AddNum(1);    // arr = [1]
medianFinder.AddNum(2);    // arr = [1, 2]
medianFinder.FindMedian(); // return 1.5 (i.e., (1 + 2) / 2)
medianFinder.AddNum(3);    // arr[1, 2, 3]
medianFinder.FindMedian(); // return 2.0

//** Arrays **/

Console.WriteLine(ExamplesArrays.numberHappy());
//Console.WriteLine(ExamplesArrays.jumpGame2([2,3,1,1,4]));
//Console.WriteLine(ExamplesArrays.jumpGame2([2,3,0,1,4]));
//Console.WriteLine(ExamplesArrays.maxSubArray([-2,1,-3,4,-1,2,1,-5,4]));

//ExamplesArrays.matrixArray();
//ExamplesArrays.rotateMatrix([[1,2,3],[4,5,6],[7,8,9]]);
//ExamplesArrays.numEnclaves([[0,0,0,0],[1,0,1,0],[0,1,1,0],[0,0,0,0]]);
// ExamplesArrays.numIslands([
//   ['1','1','1','1','0'],
//   ['1','1','0','1','0'],
//   ['1','1','0','0','0'],
//   ['0','0','0','0','0']
// ]);
//ExamplesArrays.searchInRotatedSortArray( [2,5,6,0,0,1,2], 3);
//ExamplesArrays.sortArray([5,2,3,1]);

// Console.WriteLine("** Reverse String **");
// var newString = reverseString(3, "abcdefghi");
// Console.WriteLine(newString);
// newString = reverseString(2, "abcd");
// Console.WriteLine(newString);

// Console.WriteLine("\n** Rotate Array **");
// int[] initArray = { 1, 2, 3, 4, 5, 6, 7 };

// string strArray = "{" + string.Join(",", initArray) + "}";
// Console.WriteLine("initArray: " + strArray);

// var newArray = rotateArray(initArray, 2);
// string resultado = "{" + string.Join(",", newArray) + "}";
// Console.WriteLine("reverseArray: " + resultado);

// int[] initArray = { 1, 1, 1, 1, 1 };
// Console.WriteLine("\n** SumArray Array **");
// var newArray = sumArray(initArray);
// string resultado = "{" + string.Join(",", newArray) + "}";
// Console.WriteLine("reverseArray: " + resultado);

// int[] arrayA = { 1, 2, 3, 0, 0, 0 };
// int[] arrayB = { 2, 5, 6 };

// var newArray = ExamplesArrays.mergeArray(arrayA, 3, arrayB, 3);
// var resultado = "{" + string.Join(",", newArray) + "}";
// Console.WriteLine("mergeArray: " + resultado);
