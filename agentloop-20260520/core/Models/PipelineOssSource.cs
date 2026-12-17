// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class PipelineOssSource : TeaModel {
        /// <summary>
        /// <para>The OSS data format. <c>media</c> represents audio and video, and <c>mcap</c> represents MCAP. Each file generates one record. <c>lerobot</c> represents LeRobot. Each episode generates one record. The server identifies v2.1 or v3.0 based on <c>codebase_version</c> in <c>meta/info.json</c> and supports mixed import of both versions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lerobot</para>
        /// </summary>
        [NameInMap("format")]
        [Validation(Required=false)]
        public string Format { get; set; }

        /// <summary>
        /// <para>Optional. All formats currently use the default import rules. Omit <c>formatOptions</c> or pass an empty object <c>{}</c>. Passing a non-empty object or other JSON type returns a parameter error. Query pipelines omit empty configurations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("formatOptions")]
        [Validation(Required=false)]
        public Dictionary<string, object> FormatOptions { get; set; }

        /// <summary>
        /// <para>The region where the OSS bucket resides.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-beijing</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The ARN of the RAM role used to access OSS. The role must belong to the current authenticated account and have the required OSS access permissions for the target data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:role/oss-reader</para>
        /// </summary>
        [NameInMap("roleArn")]
        [Validation(Required=false)]
        public string RoleArn { get; set; }

        /// <summary>
        /// <para>The OSS address in the format <c>oss://&lt;bucket&gt;/&lt;path&gt;</c>.</para>
        /// <list type="bullet">
        /// <item><description><c>media</c> and <c>mcap</c> support a single file or a directory ending with <c>/</c>. Directories match only files at the current level and do not recursively scan subdirectories. Audio and video addresses must not contain <c>?</c> or <c>#</c>. File extensions are case-insensitive. MCAP file names must end with lowercase <c>.mcap</c>.</description></item>
        /// <item><description><c>lerobot</c> supports a single dataset package directory or a parent directory. When a parent directory is specified, only dataset packages in its immediate subdirectories are checked.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/robot-datasets/example/</para>
        /// </summary>
        [NameInMap("uri")]
        [Validation(Required=false)]
        public string Uri { get; set; }

    }

}
