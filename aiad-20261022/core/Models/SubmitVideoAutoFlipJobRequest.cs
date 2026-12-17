// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Aiad20261022.Models
{
    public class SubmitVideoAutoFlipJobRequest : TeaModel {
        /// <summary>
        /// <para>The client token for idempotent submission. Keep the same value for retries of the same logical request, and use a new value for a new request. Maximum of 128 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>be732f4a-e217-4d88-a8b2-7c235e56168c</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The media asset ID of the source video. The video must be accessible to the current caller and in the Normal state. The file size must be greater than 0 and not exceed the current media asset size limit of 5 GiB. URLs are not accepted. The value cannot be blank or contain control characters. The length is 1 to 128 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>29fe30a0efa971f1ae2a7937aca6df02</para>
        /// </summary>
        [NameInMap("MediaId")]
        [Validation(Required=false)]
        public string MediaId { get; set; }

        /// <summary>
        /// <para>The height of the output video in pixels. This parameter is required and must be a positive integer. No default value. This parameter is not limited to portrait orientation or a 9:16 aspect ratio. Minimum value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1920</para>
        /// </summary>
        [NameInMap("OutputHeight")]
        [Validation(Required=false)]
        public int? OutputHeight { get; set; }

        /// <summary>
        /// <para>The width of the output video in pixels. This parameter is required and must be a positive integer. No default value. Minimum value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1080</para>
        /// </summary>
        [NameInMap("OutputWidth")]
        [Validation(Required=false)]
        public int? OutputWidth { get; set; }

        /// <summary>
        /// <para>The custom data in the JSON object string format, which can be retrieved when you query the job. Omit NotifyAddress or leave it empty. Maximum of 8,192 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;campaign&quot;:&quot;spring-demo&quot;}</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
