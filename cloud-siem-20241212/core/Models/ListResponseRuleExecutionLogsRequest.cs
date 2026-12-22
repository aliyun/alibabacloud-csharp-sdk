// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class ListResponseRuleExecutionLogsRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the query, exclusive. Use a UNIX timestamp in milliseconds. The maximum query time span is 31 days.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767312000000</para>
        /// </summary>
        [NameInMap("EndTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The execution mode. If you do not specify this parameter, all modes are queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>EXECUTE</b>: Formal execution.</description></item>
        /// <item><description><b>WATCH</b>: Records only the evaluation results without executing actions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>EXECUTE</para>
        /// </summary>
        [NameInMap("ExecutionMode")]
        [Validation(Required=false)]
        public string ExecutionMode { get; set; }

        /// <summary>
        /// <para>The language of the response message. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese (default).</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The match result. If you do not specify this parameter, all results are queried. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>MATCHED</b>: Matched.</description></item>
        /// <item><description><b>NOT_MATCHED</b>: Not matched.</description></item>
        /// <item><description><b>UNKNOWN</b>: Unknown.</description></item>
        /// <item><description><b>ERROR</b>: Evaluation error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>NOT_MATCHED</para>
        /// </summary>
        [NameInMap("MatchResult")]
        [Validation(Required=false)]
        public string MatchResult { get; set; }

        /// <summary>
        /// <para>A compatibility field. You do not need to specify this parameter. The number of entries per page is specified by PageSize.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>A compatibility field. You do not need to specify this parameter. Use PageNumber to specify the page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AAAAAUqc****</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The page number. Valid values: 1 to 100. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Valid values: 1 to 50. Default value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The region where the data management center is located. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>cn-hangzhou</b>: Assets in the Chinese mainland and Hong Kong (China).</description></item>
        /// <item><description><b>ap-southeast-1</b>: Assets outside China.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The ID of the automatic response rule.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>100001</para>
        /// </summary>
        [NameInMap("ResponseRuleId")]
        [Validation(Required=false)]
        public long? ResponseRuleId { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts specified when an administrator views member data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

        /// <summary>
        /// <para>The view type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: The current Alibaba Cloud account.</description></item>
        /// <item><description><b>1</b>: All accounts in the enterprise.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RoleType")]
        [Validation(Required=false)]
        public int? RoleType { get; set; }

        /// <summary>
        /// <para>The alert ID or event ID. The maximum length is 256 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>siem_0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("SourceId")]
        [Validation(Required=false)]
        public string SourceId { get; set; }

        /// <summary>
        /// <para>The start time of the query, inclusive. Use a UNIX timestamp in milliseconds.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1767225600000</para>
        /// </summary>
        [NameInMap("StartTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

    }

}
