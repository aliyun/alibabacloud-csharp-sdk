// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Emr_serverless_spark20230808.Models
{
    public class StartProcessInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The trigger method of the workflow.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BACKFILL</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The remarks.</para>
        /// 
        /// <b>Example:</b>
        /// <para>back fill test</para>
        /// </summary>
        [NameInMap("comments")]
        [Validation(Required=false)]
        public string Comments { get; set; }

        /// <summary>
        /// <para>The email address for receiving alert notifications.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:ops@example.com">ops@example.com</a></para>
        /// </summary>
        [NameInMap("email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The expected concurrency.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2</para>
        /// </summary>
        [NameInMap("expectedParallelismNumber")]
        [Validation(Required=false)]
        public int? ExpectedParallelismNumber { get; set; }

        /// <summary>
        /// <para>The business time range for data backfill.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2026-12-01 00:00:00,2026-12-03 23:59:59</para>
        /// </summary>
        [NameInMap("interval")]
        [Validation(Required=false)]
        public string Interval { get; set; }

        /// <summary>
        /// <para>Specifies whether the workflow runs in the production environment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("isProd")]
        [Validation(Required=false)]
        public bool? IsProd { get; set; }

        /// <summary>
        /// <para>The workflow definition ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12***********</para>
        /// </summary>
        [NameInMap("processDefinitionCode")]
        [Validation(Required=false)]
        public long? ProcessDefinitionCode { get; set; }

        /// <summary>
        /// <para>The product code.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SS</para>
        /// </summary>
        [NameInMap("productNamespace")]
        [Validation(Required=false)]
        public string ProductNamespace { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("regionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The execution strategy.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RUN_MODE_PARALLEL</para>
        /// </summary>
        [NameInMap("runMode")]
        [Validation(Required=false)]
        public string RunMode { get; set; }

        /// <summary>
        /// <para>The runtime queue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>root_queue</para>
        /// </summary>
        [NameInMap("runtimeQueue")]
        [Validation(Required=false)]
        public string RuntimeQueue { get; set; }

        /// <summary>
        /// <para>The version hash code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dh*********</para>
        /// </summary>
        [NameInMap("versionHashCode")]
        [Validation(Required=false)]
        public string VersionHashCode { get; set; }

        /// <summary>
        /// <para>The version number of the workflow definition.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("versionNumber")]
        [Validation(Required=false)]
        public int? VersionNumber { get; set; }

    }

}
