// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SysOM20231230.Models
{
    public class StartAIAnalysisRequest : TeaModel {
        /// <summary>
        /// <para>The analysis tool. This parameter is not required when you call the operation by using OpenAPI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gp/pyki/analysis</para>
        /// </summary>
        [NameInMap("analysisTool")]
        [Validation(Required=false)]
        public string AnalysisTool { get; set; }

        /// <summary>
        /// <para>The data enrichment.</para>
        /// </summary>
        [NameInMap("analysis_params")]
        [Validation(Required=false)]
        public List<string> AnalysisParams { get; set; }

        /// <summary>
        /// <para>The channel name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs_sysom</para>
        /// </summary>
        [NameInMap("channel")]
        [Validation(Required=false)]
        public string Channel { get; set; }

        /// <summary>
        /// <para>The process names. This parameter is optional.</para>
        /// 
        /// <b>Example:</b>
        /// <para>python_test</para>
        /// </summary>
        [NameInMap("comms")]
        [Validation(Required=false)]
        public string Comms { get; set; }

        /// <summary>
        /// <para>The creator. This parameter is not required when you call the operation by using OpenAPI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>445333</para>
        /// </summary>
        [NameInMap("created_by")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>The instance ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-wz9dej066kii4goqxxxx</para>
        /// </summary>
        [NameInMap("instance")]
        [Validation(Required=false)]
        public string Instance { get; set; }

        /// <summary>
        /// <para>The instance type. This parameter is not required when you call the operation by using OpenAPI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ip/sn/hostname</para>
        /// </summary>
        [NameInMap("instance_type")]
        [Validation(Required=false)]
        public string InstanceType { get; set; }

        /// <summary>
        /// <para>The iteration entry function. This parameter is required only in iteration mode and can be left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Class.function</para>
        /// </summary>
        [NameInMap("iteration_func")]
        [Validation(Required=false)]
        public string IterationFunc { get; set; }

        /// <summary>
        /// <para>The iteration entry module. This parameter is required only in iteration mode and can be left empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a.b.module</para>
        /// </summary>
        [NameInMap("iteration_mod")]
        [Validation(Required=false)]
        public string IterationMod { get; set; }

        /// <summary>
        /// <para>The iteration range (the iteration count refers to the number of iterations when the data collection module is activated, which is independent of the iteration count of the AI job).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[5,14]</para>
        /// </summary>
        [NameInMap("iteration_range")]
        [Validation(Required=false)]
        public List<int?> IterationRange { get; set; }

        /// <summary>
        /// <para>The PIDs of the AI job processes. You can specify multiple PIDs separated by commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2421,36547,10043</para>
        /// </summary>
        [NameInMap("pids")]
        [Validation(Required=false)]
        public string Pids { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-shenzhen</para>
        /// </summary>
        [NameInMap("region")]
        [Validation(Required=false)]
        public string Region { get; set; }

        /// <summary>
        /// <para>The AI infrastructure analysis duration. Unit: milliseconds. Default value: 2000.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2000</para>
        /// </summary>
        [NameInMap("timeout")]
        [Validation(Required=false)]
        public int? Timeout { get; set; }

        /// <summary>
        /// <para>The Alibaba Cloud user ID. This parameter is not required when you call the operation by using OpenAPI.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123423414</para>
        /// </summary>
        [NameInMap("uid")]
        [Validation(Required=false)]
        public string Uid { get; set; }

    }

}
