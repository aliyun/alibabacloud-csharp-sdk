// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class SubmitVideoSuperResolutionJobRequest : TeaModel {
        /// <summary>
        /// <para>The algorithm tier. This parameter is case-sensitive. If this parameter is not specified or is set to null, the default value is standard. Valid values: standard and pro.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pro</para>
        /// </summary>
        [NameInMap("AlgoType")]
        [Validation(Required=false)]
        public string AlgoType { get; set; }

        /// <summary>
        /// <para>The idempotence token. The token can be up to 128 characters in length and cannot contain control characters. Reuse the original value for retries. Even if other parameters change, the same token returns the task ID of the first submission. Use a new value when creating a new task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0ea79ae9-c1fd-4a98-b051-e254e7a3b427</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The media asset ID of the source video. The video must be accessible to the current caller and in the Normal state. The file size must be greater than 0 and not exceed the current media asset size limit of 5 GiB. URLs are not accepted. The value cannot be empty or contain control characters. The length must be 1 to 128 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29fe30a0efa971f1ae2a7937aca6df02</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The enhancement strength. This parameter applies only when AlgoType is set to pro. If this parameter is omitted or set to null, the default value is mid. If AlgoType is set to standard, you must omit this parameter or set it to null. Valid values: low, mid, and high.</para>
        /// 
        /// <b>Example:</b>
        /// <para>mid</para>
        /// </summary>
        [NameInMap("Strength")]
        [Validation(Required=false)]
        public string Strength { get; set; }

        /// <summary>
        /// <para>The pixel count for the short side of the output video. The long side is scaled proportionally. If this parameter is not specified or is set to null, the default value is 1080. Valid values: 720, 1080, and 1440.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1080</para>
        /// </summary>
        [NameInMap("TargetResolution")]
        [Validation(Required=false)]
        public int? TargetResolution { get; set; }

        /// <summary>
        /// <para>The custom data. Serialize a JSON object into a string with a maximum length of 8,192 characters. You can retrieve this value when querying the task. This operation does not support callbacks. Omit NotifyAddress.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;campaign&quot;:&quot;spring-demo&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
