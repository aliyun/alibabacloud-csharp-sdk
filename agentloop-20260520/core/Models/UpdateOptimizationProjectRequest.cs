// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class UpdateOptimizationProjectRequest : TeaModel {
        /// <summary>
        /// <para>The project configuration. trajectoryFilter is the trajectory filtering object, and the automation switch takes effect independently.</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The description can be up to 256 characters in length and cannot contain NUL characters. Pass an empty string to clear the description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Improve issue troubleshooting and answer accuracy</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name must be 1 to 128 single-line characters in length after leading and trailing whitespaces are removed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DingTalk Q&amp;A optimization</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>Specifies the idempotency token used for request retries. The maximum length is 256 UTF-8 bytes after leading and trailing whitespaces are removed. The gateway also accepts values passed in the JSON request body by legacy clients. If the value is passed in both places, the values must be identical.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-1234-5678-90ab-cdef12345678</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
