// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mse20190531.Models
{
    public class ListAppBySwimmingLaneGroupTagsResponseBody : TeaModel {
        /// <summary>
        /// <para>The data returned in the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;gray&quot;:[{&quot;AppId&quot;:&quot;123456abcde@12345abcde&quot;,&quot;AppName&quot;:&quot;example-app-name&quot;,&quot;Namespace&quot;:&quot;default&quot;,&quot;RegionId&quot;:&quot;cn-hangzhou&quot;,&quot;UserId&quot;:&quot;12345&quot;}]}</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public Dictionary<string, List<DataValue>> Data { get; set; }

        /// <summary>
        /// <para>The error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The additional information about the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6832e76b-bb5f-4dea-<b><b>-</b></b>********</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>True</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
