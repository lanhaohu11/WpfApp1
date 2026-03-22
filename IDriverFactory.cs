using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    public interface IDriverFactory
    {
        IProtocolDriver CreateDriver(DriverConfig config);
    }
}
