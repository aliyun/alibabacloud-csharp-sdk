// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetFuxiSensorRequest : TeaModel {
        /// <summary>
        /// <para>The legacy authentication parameter. You do not need to provide an AccessKey ID in this field for the current operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>accessId</para>
        /// </summary>
        [NameInMap("accessId")]
        [Validation(Required=false)]
        public string AccessId { get; set; }

        /// <summary>
        /// <para>The legacy authentication parameter. You do not need to provide an AccessKey secret in this field for the current operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>accessKey</para>
        /// </summary>
        [NameInMap("accessKey")]
        [Validation(Required=false)]
        public string AccessKey { get; set; }

        /// <summary>
        /// <para>The legacy authentication parameter. This parameter can be omitted because the current operation uses the request identity to access the job instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BEARER_TOKEN</para>
        /// </summary>
        [NameInMap("authType")]
        [Validation(Required=false)]
        public string AuthType { get; set; }

        /// <summary>
        /// <para>The query parameters. The value must include the log ID logId, the start time from, and the end time to. Time values are integer strings, and from must not be greater than to.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("extendParams")]
        [Validation(Required=false)]
        public Dictionary<string, string> ExtendParams { get; set; }

        /// <summary>
        /// <para>The MaxCompute service registration endpoint.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="https://service.cn-hangzhou.maxcompute.aliyun.com/api">https://service.cn-hangzhou.maxcompute.aliyun.com/api</a></para>
        /// </summary>
        [NameInMap("h")]
        [Validation(Required=false)]
        public string H { get; set; }

        /// <summary>
        /// <para>The instance ID is obtained from the path parameter instance. This query parameter can be omitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20261204000000000example</para>
        /// </summary>
        [NameInMap("instanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The project name is obtained from the path parameter project. This query parameter can be omitted.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_project</para>
        /// </summary>
        [NameInMap("projectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

        /// <summary>
        /// <para>The list of subkeys used by the selected LogView data items. If omitted, the value is an empty list.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("subkeys")]
        [Validation(Required=false)]
        public List<string> Subkeys { get; set; }

        /// <summary>
        /// <para>The legacy authentication parameter. You do not need to provide a token in this field for the current operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>token</para>
        /// </summary>
        [NameInMap("token")]
        [Validation(Required=false)]
        public string Token { get; set; }

        /// <summary>
        /// <para>The legacy account identifier. This parameter can be omitted because the current operation uses the request identity.</para>
        /// 
        /// <b>Example:</b>
        /// <para>yunKp</para>
        /// </summary>
        [NameInMap("yunKp")]
        [Validation(Required=false)]
        public string YunKp { get; set; }

    }

}
