// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class GetUserDeviceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the terminal device. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><a href="~~GetUserDevice~~">GetUserDevice</a>: Queries the details of a user terminal device.</description></item>
        /// <item><description><a href="~~ListUserDevices~~">ListUserDevices</a>: Queries user terminal devices in batches.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>36efa42d-2c32-c4dc-e3fc-8541e33a****</para>
        /// </summary>
        [NameInMap("DeviceTag")]
        [Validation(Required=false)]
        public string DeviceTag { get; set; }

    }

}
