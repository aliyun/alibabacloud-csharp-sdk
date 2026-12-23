// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class CreateOptimizationProjectRequest : TeaModel {
        /// <summary>
        /// <para>The project configuration. trajectoryFilter is the trajectory filter object, and automation switches take effect independently.</para>
        /// </summary>
        [NameInMap("config")]
        [Validation(Required=false)]
        public Dictionary<string, object> Config { get; set; }

        /// <summary>
        /// <para>The description of the optimization project. The maximum length is 256 characters. NUL characters are not allowed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Improve issue troubleshooting and answer accuracy</para>
        /// </summary>
        [NameInMap("description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The display name of the optimization project. The length must be 1 to 128 single-line characters after trimming leading and trailing whitespace.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DingTalk Q&amp;A optimization</para>
        /// </summary>
        [NameInMap("displayName")]
        [Validation(Required=false)]
        public string DisplayName { get; set; }

        /// <summary>
        /// <para>The name of the optimization project. The length must be 3 to 28 characters after trimming leading and trailing whitespace. It can contain lowercase letters, digits, hyphens, and underscores, and must start and end with a lowercase letter or digit.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dingtalk-qa</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The idempotency token. Use the same value for retries of the same request. The maximum length is 256 UTF-8 bytes after trimming leading and trailing whitespace. The gateway also accepts this value in the JSON request body from legacy clients. If the value is provided in both places, they must match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-1234-5678-90ab-cdef12345678</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
