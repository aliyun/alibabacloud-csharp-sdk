// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class CreateOpaStrategyNewRequest : TeaModel {
        /// <summary>
        /// <para>The details of the alert content included in the policy.</para>
        /// </summary>
        [NameInMap("AlarmDetail")]
        [Validation(Required=false)]
        public CreateOpaStrategyNewRequestAlarmDetail AlarmDetail { get; set; }
        public class CreateOpaStrategyNewRequestAlarmDetail : TeaModel {
            /// <summary>
            /// <para>The baseline.</para>
            /// </summary>
            [NameInMap("Baseline")]
            [Validation(Required=false)]
            public CreateOpaStrategyNewRequestAlarmDetailBaseline Baseline { get; set; }
            public class CreateOpaStrategyNewRequestAlarmDetailBaseline : TeaModel {
                /// <summary>
                /// <para>The list of baseline check items.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<CreateOpaStrategyNewRequestAlarmDetailBaselineItem> Item { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailBaselineItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the baseline check item.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539883.html">GetOpaClusterBaseLineList</a> operation to query this value (ItemKey).</para>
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
                    /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539883.html">GetOpaClusterBaseLineList</a> operation to query this value (Alias).</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>Unauthorized access to CouchDB configuration risk</para>
                    /// </summary>
                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                }

                /// <summary>
                /// <para>The risk level.</para>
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
            public CreateOpaStrategyNewRequestAlarmDetailBuildRisk BuildRisk { get; set; }
            public class CreateOpaStrategyNewRequestAlarmDetailBuildRisk : TeaModel {
                /// <summary>
                /// <para>The list of risk items.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<CreateOpaStrategyNewRequestAlarmDetailBuildRiskItem> Item { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailBuildRiskItem : TeaModel {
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
            public CreateOpaStrategyNewRequestAlarmDetailMaliciousFile MaliciousFile { get; set; }
            public class CreateOpaStrategyNewRequestAlarmDetailMaliciousFile : TeaModel {
                /// <summary>
                /// <para>The list of malicious samples.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<CreateOpaStrategyNewRequestAlarmDetailMaliciousFileItem> Item { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailMaliciousFileItem : TeaModel {
                    /// <summary>
                    /// <para>The ID of the malicious sample.</para>
                    /// <remarks>
                    /// <para>You can call the <a href="~~DescribeMatchedMaliciousNames~~">DescribeMatchedMaliciousNames</a> operation to query this value.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3685699</para>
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
            public CreateOpaStrategyNewRequestAlarmDetailSensitiveFile SensitiveFile { get; set; }
            public class CreateOpaStrategyNewRequestAlarmDetailSensitiveFile : TeaModel {
                /// <summary>
                /// <para>The list of sensitive file check items.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<CreateOpaStrategyNewRequestAlarmDetailSensitiveFileItem> Item { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailSensitiveFileItem : TeaModel {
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
            public CreateOpaStrategyNewRequestAlarmDetailVul Vul { get; set; }
            public class CreateOpaStrategyNewRequestAlarmDetailVul : TeaModel {
                /// <summary>
                /// <para>The list of vulnerabilities.</para>
                /// </summary>
                [NameInMap("Item")]
                [Validation(Required=false)]
                public List<CreateOpaStrategyNewRequestAlarmDetailVulItem> Item { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailVulItem : TeaModel {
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
                    /// <para>Microsoft Edge vul</para>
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
                public List<CreateOpaStrategyNewRequestAlarmDetailVulRiskClass> RiskClass { get; set; }
                public class CreateOpaStrategyNewRequestAlarmDetailVulRiskClass : TeaModel {
                    /// <summary>
                    /// <para>The ID of the vulnerability type. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><b>cve</b>: system vulnerability</description></item>
                    /// <item><description><b>app</b>: application vulnerability</description></item>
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
        /// <para>Notice: Deprecated.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>cfa7e2fb8c221483ba59e098c34c6****</para>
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
        /// <para>Notice: Deprecated.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>sas-test-cnnf</para>
        /// </summary>
        [NameInMap("ClusterName")]
        [Validation(Required=false)]
        [Obsolete]
        public string ClusterName { get; set; }

        /// <summary>
        /// <para>The policy description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default policy</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The list of image names.</para>
        /// </summary>
        [NameInMap("ImageName")]
        [Validation(Required=false)]
        public List<string> ImageName { get; set; }

        /// <summary>
        /// <para>The list of container labels.</para>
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
        /// <para>The list of sources included in the check. If left empty, all sources are included. Limits the ACR image sources to which the rule applies. If omitted, no filtering by source is performed.</para>
        /// </summary>
        [NameInMap("RegistryScope")]
        [Validation(Required=false)]
        public CreateOpaStrategyNewRequestRegistryScope RegistryScope { get; set; }
        public class CreateOpaStrategyNewRequestRegistryScope : TeaModel {
            /// <summary>
            /// <para>The list of excluded sources. If an image matches both an included item and an excluded item, the exclusion takes precedence.</para>
            /// </summary>
            [NameInMap("Exclude")]
            [Validation(Required=false)]
            public List<CreateOpaStrategyNewRequestRegistryScopeExclude> Exclude { get; set; }
            public class CreateOpaStrategyNewRequestRegistryScopeExclude : TeaModel {
                /// <summary>
                /// <para>The name of the ACR namespace. If only the namespace is specified, the scope covers existing and future repositories in the namespace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-team</para>
                /// </summary>
                [NameInMap("Namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The repository domain name in the image pull address, which can include a port. Use the domain name used when the image is actually pulled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry.cn-hangzhou.aliyuncs.com</para>
                /// </summary>
                [NameInMap("Registry")]
                [Validation(Required=false)]
                public string Registry { get; set; }

                /// <summary>
                /// <para>The name of the ACR repository. If specified, only this repository is matched. If omitted, the entire namespace is matched.</para>
                /// 
                /// <b>Example:</b>
                /// <para>order-api</para>
                /// </summary>
                [NameInMap("Repository")]
                [Validation(Required=false)]
                public string Repository { get; set; }

            }

            /// <summary>
            /// <para>The list of sources included in the check. If left empty, all sources are included.</para>
            /// </summary>
            [NameInMap("Include")]
            [Validation(Required=false)]
            public List<CreateOpaStrategyNewRequestRegistryScopeInclude> Include { get; set; }
            public class CreateOpaStrategyNewRequestRegistryScopeInclude : TeaModel {
                /// <summary>
                /// <para>The name of the ACR namespace. If only the namespace is specified, the scope covers existing and future repositories in the namespace.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-team</para>
                /// </summary>
                [NameInMap("Namespace")]
                [Validation(Required=false)]
                public string Namespace { get; set; }

                /// <summary>
                /// <para>The repository domain name in the image pull address, which can include a port. Use the domain name used when the image is actually pulled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>registry.cn-hangzhou.aliyuncs.com</para>
                /// </summary>
                [NameInMap("Registry")]
                [Validation(Required=false)]
                public string Registry { get; set; }

                /// <summary>
                /// <para>The name of the ACR repository. If specified, only this repository is matched. If omitted, the entire namespace is matched.</para>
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
        /// <para>The ID of the member accounts (Alibaba Cloud accounts) in the resource folder.</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        /// <summary>
        /// <para>The action to perform when the policy is matched. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: alert</description></item>
        /// <item><description><b>2</b>: block</description></item>
        /// <item><description><b>3</b>: allow</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("RuleAction")]
        [Validation(Required=false)]
        public int? RuleAction { get; set; }

        /// <summary>
        /// <para>The list of policy scopes.</para>
        /// </summary>
        [NameInMap("Scopes")]
        [Validation(Required=false)]
        public List<CreateOpaStrategyNewRequestScopes> Scopes { get; set; }
        public class CreateOpaStrategyNewRequestScopes : TeaModel {
            /// <summary>
            /// <para>The policy instance ID in the cluster.</para>
            /// <remarks>
            /// <para>Notice: This parameter is not required when you create a policy.</notice></para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>ack-p-1</para>
            /// </summary>
            [NameInMap("AckPolicyInstanceId")]
            [Validation(Required=false)]
            public string AckPolicyInstanceId { get; set; }

            /// <summary>
            /// <para>Specifies whether all namespaces are included. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>1</b>: yes</description></item>
            /// <item><description><b>0</b>: no</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AllNamespace")]
            [Validation(Required=false)]
            public int? AllNamespace { get; set; }

            /// <summary>
            /// <para>The ID of the cluster included in the policy.</para>
            /// <remarks>
            /// <para>You can call the <a href="https://help.aliyun.com/document_detail/421736.html">DescribeGroupedContainerInstances</a> operation to obtain this parameter.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>cc50d***015d2</para>
            /// </summary>
            [NameInMap("ClusterId")]
            [Validation(Required=false)]
            public string ClusterId { get; set; }

            /// <summary>
            /// <para>The list of namespaces.</para>
            /// <remarks>
            /// <para>Notice: This parameter is valid only when AllNamespace is set to 0.</notice></para>
            /// </remarks>
            /// </summary>
            [NameInMap("NamespaceList")]
            [Validation(Required=false)]
            public List<string> NamespaceList { get; set; }

        }

        /// <summary>
        /// <para>The policy ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2623574.html">ListOpaClusterStrategyNew</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <remarks>
        /// <para>Notice: This parameter is invalid when you create a policy.</notice></para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>16</para>
        /// </summary>
        [NameInMap("StrategyId")]
        [Validation(Required=false)]
        public long? StrategyId { get; set; }

        /// <summary>
        /// <para>The policy name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("StrategyName")]
        [Validation(Required=false)]
        public string StrategyName { get; set; }

        /// <summary>
        /// <para>The policy template ID.</para>
        /// <remarks>
        /// <para>You can call the <a href="https://help.aliyun.com/document_detail/2539952.html">GetOpaStrategyTemplateSummary</a> operation to obtain this parameter.</para>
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
