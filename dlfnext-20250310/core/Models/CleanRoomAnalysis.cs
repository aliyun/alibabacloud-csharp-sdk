// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class CleanRoomAnalysis : TeaModel {
        /// <summary>
        /// <para>分析唯一标识，由服务端生成，格式为 cra- 加 UUID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cra-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("analysisId")]
        [Validation(Required=false)]
        public string AnalysisId { get; set; }

        /// <summary>
        /// <para>最新版本的审批状态，取值：PENDING_REVIEW（待审批）、APPROVED（已批准）、REJECTED（已拒绝）、SUPERSEDED（已被新版本取代）。</para>
        /// 
        /// <b>Example:</b>
        /// <para>APPROVED</para>
        /// </summary>
        [NameInMap("approvalStatus")]
        [Validation(Required=false)]
        public string ApprovalStatus { get; set; }

        /// <summary>
        /// <para>分析所属 Clean Room 的 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>cr-123e4567-e89b-12d3-a456-426614174000</para>
        /// </summary>
        [NameInMap("cleanRoomId")]
        [Validation(Required=false)]
        public string CleanRoomId { get; set; }

        /// <summary>
        /// <para>最新版本的分析代码内容（敏感字段），仅 GetCleanRoomAnalysis 返回。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SELECT a.city, COUNT(*) AS cnt FROM partner_a.users a JOIN partner_b.orders b ON a.uid = b.uid GROUP BY a.city</para>
        /// </summary>
        [NameInMap("content")]
        [Validation(Required=false)]
        public string Content { get; set; }

        /// <summary>
        /// <para>最新版本分析代码内容的 64 位小写十六进制 SHA-256 校验值。</para>
        /// 
        /// <b>Example:</b>
        /// <para>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</para>
        /// </summary>
        [NameInMap("contentSha256")]
        [Validation(Required=false)]
        public string ContentSha256 { get; set; }

        /// <summary>
        /// <para>分析创建时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735689600000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>创建该分析的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("createdBy")]
        [Validation(Required=false)]
        public string CreatedBy { get; set; }

        /// <summary>
        /// <para>当前最新修订版本号，从 1 开始递增，最多 10 个版本。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("latestRevision")]
        [Validation(Required=false)]
        public int? LatestRevision { get; set; }

        /// <summary>
        /// <para>分析名称，在同一 Clean Room 内唯一，匹配 [A-Za-z][A-Za-z0-9_]{0,127}。</para>
        /// 
        /// <b>Example:</b>
        /// <para>daily_overlap_stats</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>最新版本声明的输出表定义，SQL 分析必须且仅声明 1 张输出表。</para>
        /// </summary>
        [NameInMap("outputs")]
        [Validation(Required=false)]
        public List<CleanRoomAnalysisOutput> Outputs { get; set; }

        /// <summary>
        /// <para>最新版本声明的可传入运行时参数定义，最多 50 个。</para>
        /// </summary>
        [NameInMap("parameters")]
        [Validation(Required=false)]
        public List<CleanRoomAnalysisParameter> Parameters { get; set; }

        /// <summary>
        /// <para>最新版本代码读取的资产列表，每项格式为 &lt;参与方别名&gt;.&lt;资产别名&gt;。</para>
        /// </summary>
        [NameInMap("referencedAssets")]
        [Validation(Required=false)]
        public List<string> ReferencedAssets { get; set; }

        /// <summary>
        /// <para>最新版本收到的各参与方审批记录列表，仅 GetCleanRoomAnalysis 返回。</para>
        /// </summary>
        [NameInMap("reviews")]
        [Validation(Required=false)]
        public List<CleanRoomReview> Reviews { get; set; }

        /// <summary>
        /// <para>最新版本允许发起运行的唯一参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("runnerAlias")]
        [Validation(Required=false)]
        public string RunnerAlias { get; set; }

        /// <summary>
        /// <para>最新版本指定的计算运行时类型，当前取值：MANAGED_SANDBOX。</para>
        /// 
        /// <b>Example:</b>
        /// <para>MANAGED_SANDBOX</para>
        /// </summary>
        [NameInMap("runtimeType")]
        [Validation(Required=false)]
        public string RuntimeType { get; set; }

        /// <summary>
        /// <para>分析语言类型，当前取值：SQL。</para>
        /// 
        /// <b>Example:</b>
        /// <para>SQL</para>
        /// </summary>
        [NameInMap("type")]
        [Validation(Required=false)]
        public string Type { get; set; }

        /// <summary>
        /// <para>分析最近一次更新时间，Unix 毫秒时间戳。</para>
        /// 
        /// <b>Example:</b>
        /// <para>1735693200000</para>
        /// </summary>
        [NameInMap("updatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

        /// <summary>
        /// <para>最近一次更新该分析的调用方主体 ARN。</para>
        /// 
        /// <b>Example:</b>
        /// <para>acs:ram::1234567890123456:root</para>
        /// </summary>
        [NameInMap("updatedBy")]
        [Validation(Required=false)]
        public string UpdatedBy { get; set; }

        /// <summary>
        /// <para>创建该分析的参与方别名。</para>
        /// 
        /// <b>Example:</b>
        /// <para>partner_a</para>
        /// </summary>
        [NameInMap("uploaderAlias")]
        [Validation(Required=false)]
        public string UploaderAlias { get; set; }

    }

}
