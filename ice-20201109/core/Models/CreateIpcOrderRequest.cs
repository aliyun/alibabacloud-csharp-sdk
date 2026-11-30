// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class CreateIpcOrderRequest : TeaModel {
        /// <summary>
        /// <para>The capability. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>understand: image understanding, supporting 300 image understanding tasks per day</description></item>
        /// <item><description>understand-reid: image understanding with ReID, supporting 300 image understanding tasks per day</description></item>
        /// <item><description>search: search, supporting 75 searches per day</description></item>
        /// <item><description>understand-search: image understanding and search, supporting 300 image understanding tasks and 75 searches per day</description></item>
        /// <item><description>understand-reid-search: image understanding with ReID and search, supporting 300 image understanding tasks and 75 searches per day</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>understand</para>
        /// </summary>
        [NameInMap("Capability")]
        [Validation(Required=false)]
        public string Capability { get; set; }

        /// <summary>
        /// <para>The device ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>d123</para>
        /// </summary>
        [NameInMap("DeviceId")]
        [Validation(Required=false)]
        public string DeviceId { get; set; }

        /// <summary>
        /// <para>The subscription period. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>month: monthly subscription, calculated as 30 days</description></item>
        /// <item><description>quarter: quarterly subscription, calculated as 90 days</description></item>
        /// <item><description>year: annual subscription, calculated as 365 days</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>month</para>
        /// </summary>
        [NameInMap("Period")]
        [Validation(Required=false)]
        public string Period { get; set; }

    }

}
