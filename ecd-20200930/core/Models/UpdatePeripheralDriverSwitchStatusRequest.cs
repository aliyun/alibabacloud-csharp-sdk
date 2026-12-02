// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecd20200930.Models
{
    public class UpdatePeripheralDriverSwitchStatusRequest : TeaModel {
        /// <summary>
        /// <para>The driver ownership type for which to set the peripheral driver enabling status.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>WUYING</para>
        /// </summary>
        [NameInMap("DriverOwnerType")]
        [Validation(Required=false)]
        public string DriverOwnerType { get; set; }

        /// <summary>
        /// <para>The enabling status of the peripheral driver. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ENABLED: Enabled.</description></item>
        /// <item><description>DISABLED: Disabled.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ENABLED</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

    }

}
