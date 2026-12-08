// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class GetPeripheralDriverSwitchStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ownership type of the peripheral driver to query.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WUYING</para>
        /// </summary>
        [NameInMap("DriverOwnerType")]
        [Validation(Required=false)]
        public string DriverOwnerType { get; set; }

    }

}
