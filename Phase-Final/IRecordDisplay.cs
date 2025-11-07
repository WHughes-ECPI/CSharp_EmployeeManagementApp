/*******************************************************************
* Name: Will Hughes
* Date: 11/1/2025
* Assignment: SDC320 Week 4 Project
*
* This is the interface IRecordDisplay that enforces
* a uniform display row across entities.
* Future migration of  ToDisplayRow() method to this interface for 
* modularity.
*/

namespace EmployeeApp
{
    public interface IRecordDisplay
    {
        string ToDisplayRow();
    }
}