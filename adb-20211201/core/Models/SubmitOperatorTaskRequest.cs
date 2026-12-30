// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Adb20211201.Models
{
    public class SubmitOperatorTaskRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the database cluster, which is the AnalyticDB for MySQL Data Lakehouse Edition instance to which the online operator service belongs.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>am-bp19aaaaaa****</para>
        /// </summary>
        [NameInMap("DBClusterId")]
        [Validation(Required=false)]
        public string DBClusterId { get; set; }

        /// <summary>
        /// <para>The idempotency key. The value must be 1 to 128 characters in length. If this parameter is omitted, the server generates a random value. When the same key and identical request parameters are used, strict idempotent deduplication is applied. A resubmitted request directly returns the latest snapshot of the existing task without duplicate processing or billing. If the same key is used but the parameters are different, the IDEMPOTENCY_CONFLICT business error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>resize-20261222-0001</para>
        /// </summary>
        [NameInMap("IdempotencyKey")]
        [Validation(Required=false)]
        public string IdempotencyKey { get; set; }

        /// <summary>
        /// <para>The JSON string of the input item array. The array must contain 1 to 50 items. Undeclared fields are not accepted. Each item can optionally include id (unique within the batch, must match ^[a-zA-Z0-9_-]{1,64}$; if omitted, item_0, item_1, and so on are generated in input order), uri (a managed internal lake path or an authorized customer-owned oss:// path, 1 to 4,096 characters in length; or a customer-signed internal network HTTPS GET input URL that hits the allowed_http_hosts whitelist in pure tagging read-only mode), text (plain text input, up to 32,768 characters), payload (an operator-specific structured input object, up to 32 KB), and source_version (the ETag or VersionId lock of the source object, 1 to 256 characters). The total JSON size of inputs and parameters must not exceed 256 KB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;uri&quot;:&quot;oss://bucket/img/a.png&quot;},{&quot;id&quot;:&quot;item_b&quot;,&quot;uri&quot;:&quot;oss://bucket/img/b.png&quot;}]</para>
        /// </summary>
        [NameInMap("Inputs")]
        [Validation(Required=false)]
        public string Inputs { get; set; }

        /// <summary>
        /// <para>The name of the operator. The value must be 1 to 64 characters in length. By default, the current cluster enables the resize_image and redact_image operators. The actual available operators are subject to the cluster version and the hot configuration whitelist. If the operator is not supported or enabled, the HTTP 200 business error OPERATOR_NOT_FOUND or OPERATOR_DISABLED is returned.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>resize_image</para>
        /// </summary>
        [NameInMap("Operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <summary>
        /// <para>The JSON string of the output configuration object. It only contains prefix (1 to 1,024 characters), which points to a managed internal lake or an authorized customer-owned oss:// non-root subdirectory prefix. Pointing to internal private directories is prohibited. This parameter is required for operators that need to write files. Otherwise, items that generate file artifacts will fail. It can be omitted for pure tagging read-only operators.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;prefix&quot;:&quot;oss://bucket/mmkb-out/&quot;}</para>
        /// </summary>
        [NameInMap("Output")]
        [Validation(Required=false)]
        public string Output { get; set; }

        /// <summary>
        /// <para>The JSON string of the operator-specific parameter object. The size must not exceed 32 KB. It is dynamically validated by mmops.online manifest.parameters_schema. If omitted, it is equivalent to an empty object. resize_image supports parameters such as width and output_format. redact_image supports targets, output_mode, and engine_profile. engine_profile only allows vlm and vlm_max. If the value is not in the allowed list of the operator or cluster, the ENGINE_PROFILE_FORBIDDEN business error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;width&quot;:150,&quot;output_format&quot;:&quot;png&quot;}</para>
        /// </summary>
        [NameInMap("Parameters")]
        [Validation(Required=false)]
        public string Parameters { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>v1</para>
        /// </summary>
        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
