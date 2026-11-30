// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class SubmitCopyrightExtractJobShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The video file from which the watermark is to be extracted.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>The region of the OSS file or media asset must be the same as the region of the current IMS instance.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Input")]
        [Validation(Required=false)]
        public string InputShrink { get; set; }

        /// <summary>
        /// <para>The watermark job parameters in JSON string format. The following parameters are supported:</para>
        /// <list type="bullet">
        /// <item><description><para>algoType: the algorithm type. Default value: v1. The extraction algorithm type must be the same as the algorithm type used for embedding.</para>
        /// <list type="bullet">
        /// <item><description>v1: the copyright extraction API operation for long videos.</description></item>
        /// <item><description>v2: the copyright extraction API operation for short videos.</description></item>
        /// </list>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;algoType&quot;:&quot;v2&quot;}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

        /// <summary>
        /// <para>The custom user data. The maximum length is 1,024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123</para>
        /// </summary>
        [NameInMap("UserData")]
        [Validation(Required=false)]
        public string UserData { get; set; }

    }

}
