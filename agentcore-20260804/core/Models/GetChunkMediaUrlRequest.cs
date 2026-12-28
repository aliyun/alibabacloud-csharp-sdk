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
        /// <para>The media variant to download. This parameter is optional. If specified, only one uppercase value is allowed.</para>
        /// <list type="bullet">
        /// <item><description>IMAGE: Applies to image chunks and returns an image by default.</description></item>
        /// <item><description>CLIP: Applies to audio and video chunks and returns an audio or video clip by default.</description></item>
        /// <item><description>FRAME: Applies only to video chunks with representative frames and returns a representative frame image. The image may not correspond to the exact time point matched in the search.</description></item>
        /// </list>
        /// <para>If the specified media variant does not match the chunk type, or if a video clip has no available representative frame when FRAME is requested, the operation returns 404 Resource.NotFound.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FRAME</para>
        /// </summary>
        [NameInMap("mediaVariant")]
        [Validation(Required=false)]
        public string MediaVariant { get; set; }

    }

}
