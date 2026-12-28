// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class UpdateOpaStrategyNewRequest : TeaModel {
        /// <summary>
        /// <para>The details of the alert content included in the policy.</para>
        /// </summary>
        [NameInMap("AlarmDetail")]
        [Validation(Required=false)]
        public UpdateOpaStrategyNewRequestAlarmDetail AlarmDetail { get; set; }
        public class UpdateOpaStrategyNewRequestAlarmDetail : TeaModel {
            /// <summary>
            /// <para>The baseline risk information.</para>
            /// </summary>
            [NameInMap("Baseline")]
            [Validation(Required=false)]
            public UpdateOpaStrategyNewRequestAlarmDetailBaseline Baseline { get; set; }
            public class UpdateOpaStrategyNewRequestAlarmDetailBaseline : TeaModel {
                /// <summary>
                /// <para>The baseline item information.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailBaselineItem> Item { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailBaselineItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the baseline check item.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539883.html">GetOpaClusterBaseLineList</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>hc.image.checklist.identify.hc_exploit_couchdb_linux.item</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the baseline check item.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539883.html">GetOpaClusterBaseLineList</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>passwd</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of risk levels.</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public List<string> RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The information about risky image build commands.</para>
            /// </summary>
            [NameInMap("BuildRisk")]
            [Validation(Required=false)]
            public UpdateOpaStrategyNewRequestAlarmDetailBuildRisk BuildRisk { get; set; }
            public class UpdateOpaStrategyNewRequestAlarmDetailBuildRisk : TeaModel {
                /// <summary>
                /// <para>The list of risk items.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailBuildRiskItem> Item { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailBuildRiskItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the risky image build command type.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~ListImageBuildRiskItem~~">ListImageBuildRiskItem</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the risky image build command type.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~ListImageBuildRiskItem~~">ListImageBuildRiskItem</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of risk levels.</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public List<string> RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The malicious sample information.</para>
            /// </summary>
            [NameInMap("MaliciousFile")]
            [Validation(Required=false)]
            public UpdateOpaStrategyNewRequestAlarmDetailMaliciousFile MaliciousFile { get; set; }
            public class UpdateOpaStrategyNewRequestAlarmDetailMaliciousFile : TeaModel {
                /// <summary>
                /// <para>The list of malicious samples.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailMaliciousFileItem> Item { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailMaliciousFileItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the malicious sample.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~DescribeMatchedMaliciousNames~~">DescribeMatchedMaliciousNames</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>65201</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the malicious sample.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~DescribeMatchedMaliciousNames~~">DescribeMatchedMaliciousNames</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>abnormal binary file</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of risk levels.</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public List<string> RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The sensitive file information.</para>
            /// </summary>
            [NameInMap("SensitiveFile")]
            [Validation(Required=false)]
            public UpdateOpaStrategyNewRequestAlarmDetailSensitiveFile SensitiveFile { get; set; }
            public class UpdateOpaStrategyNewRequestAlarmDetailSensitiveFile : TeaModel {
                /// <summary>
                /// <para>The list of sensitive file check items.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailSensitiveFileItem> Item { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailSensitiveFileItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the sensitive file type.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~GetSensitiveDefineRuleConfig~~">GetSensitiveDefineRuleConfig</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>key</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the sensitive file type.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~GetSensitiveDefineRuleConfig~~">GetSensitiveDefineRuleConfig</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>name</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of risk levels.</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public List<string> RiskLevel { get; set; }

            }

            /// <summary>
            /// <para>The vulnerability item information.</para>
            /// </summary>
            [NameInMap("Vul")]
            [Validation(Required=false)]
            public UpdateOpaStrategyNewRequestAlarmDetailVul Vul { get; set; }
            public class UpdateOpaStrategyNewRequestAlarmDetailVul : TeaModel {
                /// <summary>
                /// <para>The list of vulnerabilities.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailVulItem> Item { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailVulItem : TeaModel {
                    /// <summary>
                    /// <para>The vulnerability ID.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/471928.html">DescribeVulListPage</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>CVE-2023-36034</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The vulnerability name.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/471928.html">DescribeVulListPage</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>oval:com.redhat.rhsa:def:20227002</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of vulnerability types.</para>
                /// </summary>
                [NameInMap("RiskClass")]
                [Validation(Required=false)]
                public List<UpdateOpaStrategyNewRequestAlarmDetailVulRiskClass> RiskClass { get; set; }
                public class UpdateOpaStrategyNewRequestAlarmDetailVulRiskClass : TeaModel {
                    /// <summary>
                    /// <para>The ID of the vulnerability type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>cve</b>: System vulnerability</description></item>
                    /// <item><description><b>app</b>: Application vulnerability</description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>cve</para>
                    /// </summary>
                    [NameInMap("Id")]
                    [Validation(Required=false)]
                    public string Id { get; set; }

                    /// <summary>
                    /// <para>The name of the vulnerability type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>System vulnerability</b></description></item>
                    /// <item><description><b>Application vulnerability</b></description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>System vulnerability</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The list of risk levels.</para>
                /// </summary>
                [NameInMap("RiskLevel")]
                [Validation(Required=false)]
                public List<string> RiskLevel { get; set; }

            }

        }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The cluster ID.</para>
        /// <remarks>
        /// <para>Notice: <b>[Deprecated]</b> Use the Scopes parameter to specify the effective cluster scope.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>c870ec78ecbcb41d2a35c679823ef****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        [Obsolete]
        public string ClusterId { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The cluster name.</para>
        /// <remarks>
        /// <para>Notice: <b>[Deprecated]</b></notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>docker-law</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        [Obsolete]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The policy description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4566</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of image names included in the policy.</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public List<string> ImageName { get; set; }

        /// <summary>
        /// <para>The list of image tags included in the policy.</para>
        /// </summary>
        [NameInMap("Label")]
        [Validation(Required=false)]
        public List<string> Label { get; set; }

        /// <summary>
        /// <para>Specifies whether the policy supports malicious images from the Internet. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Supported.</description></item>
        /// <item><description><b>false</b>: Not supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("MaliciousImage")]
        [Validation(Required=false)]
        public bool? MaliciousImage { get; set; }

        /// <summary>
        /// <para>The ACR image sources to which the restriction rules apply. If omitted during creation, no source filtering is applied. If omitted during an update, the original configuration is retained.</para>
        /// </summary>
        [NameInMap("RegistryScope")]
        [Validation(Required=false)]
        public UpdateOpaStrategyNewRequestRegistryScope RegistryScope { get; set; }
        public class UpdateOpaStrategyNewRequestRegistryScope : TeaModel {
            /// <summary>
            /// <para>Specifies whether to clear the configured sources. Set to true to clear both the include and exclude lists.</para>
            /// </summary>
            [NameInMap("Clear")]
            [Validation(Required=false)]
            public bool? Clear { get; set; }

            /// <summary>
            /// <para>The list of sources to exclude. If an image matches both an include item and an exclude item, the exclude item takes precedence.</para>
            /// </summary>
            [NameInMap("Exclude")]
            [Validation(Required=false)]
            public List<UpdateOpaStrategyNewRequestRegistryScopeExclude> Exclude { get; set; }
            public class UpdateOpaStrategyNewRequestRegistryScopeExclude : TeaModel {
                /// <summary>
                /// <para>The ACR namespace name. If only the namespace is specified, the scope covers both existing and future repositories within it.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-team</para>
                /// </summary>
                [NameInMap("Namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The repository domain name in the image pull address, which can include a port. Use the domain name that is actually used when pulling the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry.cn-hangzhou.aliyuncs.com</para>
                /// </summary>
                [NameInMap("Registry")]
                [Validation(Required=false)]
                public string Registry { get; set; }

                /// <summary>
                /// <para>The ACR repository name. If specified, only this repository is matched. If omitted, the entire namespace is matched.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order-api</para>
                /// </summary>
                [NameInMap("Repository")]
                [Validation(Required=false)]
                public string Repository { get; set; }

            }

            /// <summary>
            /// <para>The list of sources to include in the check. If left empty, all sources are included.</para>
            /// </summary>
            [NameInMap("Include")]
            [Validation(Required=false)]
            public List<UpdateOpaStrategyNewRequestRegistryScopeInclude> Include { get; set; }
            public class UpdateOpaStrategyNewRequestRegistryScopeInclude : TeaModel {
                /// <summary>
                /// <para>The ACR namespace name. If only the namespace is specified, the scope covers both existing and future repositories within it.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-team</para>
                /// </summary>
                [NameInMap("Namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The repository domain name in the image pull address, which can include a port. Use the domain name that is actually used when pulling the image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry.cn-hangzhou.aliyuncs.com</para>
                /// </summary>
                [NameInMap("Registry")]
                [Validation(Required=false)]
                public string Registry { get; set; }

                /// <summary>
                /// <para>The ACR repository name. If specified, only this repository is matched. If omitted, the entire namespace is matched.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order-api</para>
                /// </summary>
                [NameInMap("Repository")]
                [Validation(Required=false)]
                public string Repository { get; set; }

            }

        }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The action to perform when the policy is triggered. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: Alert.</description></item>
        /// <item><description><b>2</b>: Block.</description></item>
        /// <item><description><b>3</b>: Allow.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RuleAction")]
        [Validation(Required=false)]
        public int? RuleAction { get; set; }

        /// <summary>
        /// <para>The scope.</para>
        /// </summary>
        [NameInMap("Scopes")]
        [Validation(Required=false)]
        public List<UpdateOpaStrategyNewRequestScopes> Scopes { get; set; }
        public class UpdateOpaStrategyNewRequestScopes : TeaModel {
            /// <summary>
            /// <para>The instance ID of the policy in the cluster.</para>
            /// <remarks>
            /// <para>You can invoke the <a href="~~GetOpaStrategyDetailNew~~">GetOpaStrategyDetailNew</a> operation to obtain the value of this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ack-1</para>
            /// </summary>
            [NameInMap("AckPolicyInstanceId")]
            [Validation(Required=false)]
            public string AckPolicyInstanceId { get; set; }

            /// <summary>
            /// <para>Specifies whether to include all namespaces. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: No.</description></item>
            /// <item><description><b>1</b>: Yes.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AllNamespace")]
            [Validation(Required=false)]
            public int? AllNamespace { get; set; }

            /// <summary>
            /// <para>The ID of the container cluster.</para>
            /// <remarks>
            /// <para>You can call the <a href="~~DescribeGroupedContainerInstances~~">DescribeGroupedContainerInstances</a> operation to obtain the value of this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cdcb56a931c**</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The list of namespaces.</para>
            /// <remarks>
            /// <para>Notice: This parameter takes effect only when AllNamespace is set to 0.</notice></para>
            /// </remarks>
            /// </summary>
            [NameInMap("NamespaceList")]
            [Validation(Required=false)]
            public List<string> NamespaceList { get; set; }

        }

        /// <summary>
        /// <para>The policy ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2623574.html">ListOpaClusterStrategyNew</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1003</para>
        /// </summary>
        [NameInMap("StrategyId")]
        [Validation(Required=false)]
        public long? StrategyId { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("StrategyName")]
        [Validation(Required=false)]
        public string StrategyName { get; set; }

        /// <summary>
        /// <para>The policy template ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539952.html">GetOpaStrategyTemplateSummary</a> operation to obtain the value of this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>109</para>
        /// </summary>
        [NameInMap("StrategyTemplateId")]
        [Validation(Required=false)]
        public long? StrategyTemplateId { get; set; }

        /// <summary>
        /// <para>Specifies whether the policy supports unscanned images. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: Supported.</description></item>
        /// <item><description><b>false</b>: Not supported.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("UnScanedImage")]
        [Validation(Required=false)]
        public bool? UnScanedImage { get; set; }

        /// <summary>
        /// <para>The whitelist.</para>
        /// </summary>
        [NameInMap("WhiteList")]
        [Validation(Required=false)]
        public List<string> WhiteList { get; set; }

    }

}
