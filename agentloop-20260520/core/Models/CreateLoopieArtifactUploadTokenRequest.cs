// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateLoopieArtifactUploadTokenRequest : TeaModel {
        /// <summary>
        /// <para>The upload directory. If you leave this parameter empty, the default directory is used. If you specify a value, it must start with upload/ and end with /. The maximum length of the path is 1024 bytes.</para>
        /// 
        /// <b>Example:</b>
        /// <para>upload/</para>
        /// </summary>
        [NameInMap("artifactPath")]
        [Validation(Required=false)]
        public string ArtifactPath { get; set; }

        /// <summary>
        /// <para>The business name of the Loopie assistant. Set this parameter to agentloop_bot.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>agentloop_bot</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

    }

}
