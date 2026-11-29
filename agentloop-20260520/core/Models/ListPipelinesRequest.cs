// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentLoop20260520.Models
{
    public class ListPipelinesRequest : TeaModel {
        /// <summary>
        /// <para>The maximum number of pipelines to return in the current request. Default value: 20. Maximum value: 100.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token. Pass the nextToken value from the previous response to retrieve the next page. Do not specify this parameter for the first request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MTIzNDU2Nzg5MA==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The pipeline type used for filtering. Valid values: PROCESSING (data processing) and ORCHESTRATION (orchestration task). Default value: PROCESSING.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ORCHESTRATION</para>
        /// </summary>
        [NameInMap("pipelineKind")]
        [Validation(Required=false)]
        public string PipelineKind { get; set; }

        /// <summary>
        /// <para>The pipeline name used for filtering. Exact match is supported. If you do not specify this parameter, pipelines are not filtered by name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-pipeline</para>
        /// </summary>
        [NameInMap("pipelineName")]
        [Validation(Required=false)]
        public string PipelineName { get; set; }

        /// <summary>
        /// <para>The schedule status used for filtering. Valid values: None (no schedule), Active, Paused, and Terminated. If you do not specify this parameter, pipelines are not filtered by schedule status.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Active</para>
        /// </summary>
        [NameInMap("scheduleStatus")]
        [Validation(Required=false)]
        public string ScheduleStatus { get; set; }

        /// <summary>
        /// <para>The schedule type used for filtering. Valid values: RunOnce (single execution) and Scheduled (periodic scheduling). If you do not specify this parameter, pipelines are not filtered by schedule type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RunOnce</para>
        /// </summary>
        [NameInMap("scheduleType")]
        [Validation(Required=false)]
        public string ScheduleType { get; set; }

        /// <summary>
        /// <para>The name of the output dataset used for exact match filtering. This parameter matches regular sinks, conditional branch sinks, and default sinks. If you do not specify this parameter, pipelines are not filtered by sink name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>my-dataset</para>
        /// </summary>
        [NameInMap("sinkName")]
        [Validation(Required=false)]
        public string SinkName { get; set; }

    }

}
