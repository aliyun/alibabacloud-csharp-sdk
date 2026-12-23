// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class AddNisTrafficAnalyzerDataMappingRequest : TeaModel {
        /// <summary>
        /// <para>待关联的数据源 ID。业务必填。TrFlowlog 和 VpcFlowlog 填写流日志 ID，不能填写转发路由器、VPC 或交换机 ID；CbwpMetric 填写共享带宽实例 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>fl-bp1example****</para>
        /// </summary>
        [NameInMap("DataSourceId")]
        [Validation(Required=false)]
        public string DataSourceId { get; set; }

        /// <summary>
        /// <para>数据源所属账号 ID，使用数字字符串。当前账号接入可不传；该参数不提供跨账号访问授权。</para>
        /// 
        /// <b>Example:</b>
        /// <para>190681413861****</para>
        /// </summary>
        [NameInMap("DataSourceOwnerId")]
        [Validation(Required=false)]
        public string DataSourceOwnerId { get; set; }

        /// <summary>
        /// <para>数据源所在的地域 ID。业务必填。请填写数据源的实际地域，且该地域需支持所选类型的数据源接入。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("DataSourceRegionId")]
        [Validation(Required=false)]
        public string DataSourceRegionId { get; set; }

        /// <summary>
        /// <para>业务必填。数据源类型，区分大小写。</para>
        /// <list type="bullet">
        /// <item><description><c>TrFlowlog</c>：转发路由器流日志。</description></item>
        /// <item><description><c>VpcFlowlog</c>：VPC 流日志。</description></item>
        /// <item><description><c>CbwpMetric</c>：共享带宽指标数据。</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>VpcFlowlog</para>
        /// </summary>
        [NameInMap("DataSourceType")]
        [Validation(Required=false)]
        public string DataSourceType { get; set; }

        /// <summary>
        /// <para>是否只校验请求。</para>
        /// <list type="bullet">
        /// <item><description><c>true</c>：校验参数、资源归属和接入条件，不创建映射；校验通过返回错误码 <c>DryRunOperation</c>。</description></item>
        /// <item><description><c>false</c> 或不传：执行添加。</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>数据源映射的名称，用于识别该关联。</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-flowlog-main</para>
        /// </summary>
        [NameInMap("MappingName")]
        [Validation(Required=false)]
        public string MappingName { get; set; }

        /// <summary>
        /// <para>流量分析器 ID。业务必填，不能省略。分析器需属于当前调用账号且处于允许添加数据源的状态。</para>
        /// 
        /// <b>Example:</b>
        /// <para>nta-e821ed6cdb504a4e****</para>
        /// </summary>
        [NameInMap("TrafficAnalyzerId")]
        [Validation(Required=false)]
        public string TrafficAnalyzerId { get; set; }

    }

}
