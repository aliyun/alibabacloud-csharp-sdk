// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitImageCopyrightRequest : TeaModel {
        /// <summary>
        /// <para>The watermark information.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>T-Head Semiconductor</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The OSS output path for the watermarked image.</para>
        /// <remarks>
        /// <para>The region of the OSS bucket must be the same as the region of MPS.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;Bucket&quot;:&quot;abc-test&quot;,&quot;Location&quot;:&quot;oss-cn-shanghai&quot;,&quot;Object&quot;:&quot;out.jpeg&quot;}</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The watermark parameters. Metric description:</para>
        /// <list type="bullet">
        /// <item><description>width: the width of the output image.</description></item>
        /// <item><description>height: the height of the output image.</description></item>
        /// <item><description>afa: the transparent value of the watermark image. Valid values: 0 to 255.</description></item>
        /// <item><description>type: the watermark type. Valid values: 0 (Algorithm 0, applicable to game rendering) and 1 (Algorithm 1, applicable to general app rendering).</description></item>
        /// <item><description>version: the watermark version. Only 0 is supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;width&quot;:2999, &quot;height&quot;:2999, &quot;afa&quot;: 3, &quot;type&quot;:1, &quot;version&quot;:0}</para>
        /// </summary>
        [NameInMap("Params")]
        [Validation(Required=false)]
        public string Params { get; set; }

    }

}
