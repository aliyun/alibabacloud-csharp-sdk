// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class GetChunkMediaUrlRequest : TeaModel {
        /// <summary>
        /// <para>The media access token. Pass the mediaToken returned during chunk retrieval or query exactly as it is. Pass only one non-empty value with a maximum length of 512 characters. The token is valid for 15 minutes. After it expires, retrieve or query the chunk again. Do not pass the chunkToken used for editing chunks.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ev1.asset-example.1.1797387240.****</para>
        /// </summary>
        [NameInMap("mediaToken")]
        [Validation(Required=false)]
        public string MediaToken { get; set; }

        /// <summary>
        /// <para>The media format to download. This parameter is optional. If specified, only one uppercase value is allowed.</para>
        /// <list type="bullet">
        /// <item><description><c>IMAGE</c>: Applicable to image chunks. Returns an image by default.</description></item>
        /// <item><description><c>CLIP</c>: Applicable to audio and video chunks. Returns an audio or video clip by default.</description></item>
        /// <item><description><c>FRAME</c>: Applicable only to video chunks with representative frames. Returns a representative frame image, which may not correspond to the exact timestamp of the search hit.</description></item>
        /// </list>
        /// <para>If the specified media format does not match the chunk type, or if no representative frame is available for the video clip when <c>FRAME</c> is requested, the operation returns <c>404 Resource.NotFound</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FRAME</para>
        /// </summary>
        [NameInMap("mediaVariant")]
        [Validation(Required=false)]
        public string MediaVariant { get; set; }

    }

}
