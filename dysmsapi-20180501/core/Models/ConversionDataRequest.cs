// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20180501.Models
{
    public class ConversionDataRequest : TeaModel {
        /// <summary>
        /// <para>The reported value for conversion rate monitoring.</para>
        /// <remarks>
        /// <para>The value must be of the double type and fall within the range of [0, 1].</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0.53</para>
        /// </summary>
        [NameInMap("ConversionRate")]
        [Validation(Required=false)]
        public string ConversionRate { get; set; }

        /// <summary>
        /// <para>The time when the conversion rate is observed. The value must be a UNIX timestamp in milliseconds.</para>
        /// <remarks>
        /// <para>If this parameter is not specified, the current timestamp is used by default.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1349055900000</para>
        /// </summary>
        [NameInMap("ReportTime")]
        [Validation(Required=false)]
        public long? ReportTime { get; set; }

    }

}
