// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20190910.Models
{
    public class DescribeRulesResponseBody : TeaModel {
        /// <summary>
        /// <para>The automatic update status of the rule group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>1: automatic update</para>
        /// </description></item>
        /// <item><description><para>2: no automatic update</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("IsSubscribe")]
        [Validation(Required=false)]
        public long? IsSubscribe { get; set; }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>D7861F61-5B61-46CE-A47C-*</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The name of the regular expression rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test111</para>
        /// </summary>
        [NameInMap("RuleGroupName")]
        [Validation(Required=false)]
        public string RuleGroupName { get; set; }

        /// <summary>
        /// <para>The ID of the regular expression rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1012</para>
        /// </summary>
        [NameInMap("RuleGroupTemplateId")]
        [Validation(Required=false)]
        public string RuleGroupTemplateId { get; set; }

        /// <summary>
        /// <para>The name of the rule group.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rule_group_test</para>
        /// </summary>
        [NameInMap("RuleGroupTemplateName")]
        [Validation(Required=false)]
        public string RuleGroupTemplateName { get; set; }

        /// <summary>
        /// <para>The list of rules.</para>
        /// </summary>
        [NameInMap("Rules")]
        [Validation(Required=false)]
        public List<DescribeRulesResponseBodyRules> Rules { get; set; }
        public class DescribeRulesResponseBodyRules : TeaModel {
            /// <summary>
            /// <para>The application type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: general</description></item>
            /// <item><description><b>1</b>: WordPress</description></item>
            /// <item><description><b>2</b>: DedeCMS</description></item>
            /// <item><description><b>3</b>: Discuz</description></item>
            /// <item><description><b>4</b>: phpCMS</description></item>
            /// <item><description><b>5</b>: ECShop</description></item>
            /// <item><description><b>6</b>: ShopEx</description></item>
            /// <item><description><b>7</b>: Drupal</description></item>
            /// <item><description><b>8</b>: Joomla</description></item>
            /// <item><description><b>9</b>: MetInfo</description></item>
            /// <item><description><b>10</b>: Struts2</description></item>
            /// <item><description><b>11</b>: SpringBoot</description></item>
            /// <item><description><b>12</b>: JBoss</description></item>
            /// <item><description><b>13</b>: WebLogic</description></item>
            /// <item><description><b>14</b>: WebSphere</description></item>
            /// <item><description><b>15</b>: Tomcat</description></item>
            /// <item><description><b>16</b>: ES</description></item>
            /// <item><description><b>17</b>: ThinkPHP</description></item>
            /// <item><description><b>18</b>: Fastjson</description></item>
            /// <item><description><b>19</b>: ImageMagick</description></item>
            /// <item><description><b>20</b>: PHPWind</description></item>
            /// <item><description><b>21</b>: PHPAdmin</description></item>
            /// <item><description><b>99</b>: other</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>15</para>
            /// </summary>
            [NameInMap("ApplicationType")]
            [Validation(Required=false)]
            public int? ApplicationType { get; set; }

            /// <summary>
            /// <para>The CVE ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CVE-2021-*</para>
            /// </summary>
            [NameInMap("CveId")]
            [Validation(Required=false)]
            public string CveId { get; set; }

            /// <summary>
            /// <para>The CVE link.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://avd.aliyun.com/">https://avd.aliyun.com/</a></para>
            /// </summary>
            [NameInMap("CveUrl")]
            [Validation(Required=false)]
            public string CveUrl { get; set; }

            /// <summary>
            /// <para>The description of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Default</para>
            /// </summary>
            [NameInMap("Description")]
            [Validation(Required=false)]
            public string Description { get; set; }

            /// <summary>
            /// <para>The protection type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>11</b>: SQL injection      </description></item>
            /// <item><description><b>12</b>: cross-site scripting (XSS)              </description></item>
            /// <item><description><b>13</b>: code execute    </description></item>
            /// <item><description><b>14</b>: CRLF      </description></item>
            /// <item><description><b>15</b>: local file inclusion (LFI) </description></item>
            /// <item><description><b>16</b>: remote file inclusion (RFI)</description></item>
            /// <item><description><b>17</b>: webshell             </description></item>
            /// <item><description><b>19</b>: cross-site request forgery            </description></item>
            /// <item><description><b>20</b>: other               </description></item>
            /// <item><description><b>21</b>: SEMA</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>11</para>
            /// </summary>
            [NameInMap("ProtectionType")]
            [Validation(Required=false)]
            public int? ProtectionType { get; set; }

            /// <summary>
            /// <para>The risk level of the rule. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>0</b>: high risk</description></item>
            /// <item><description><b>1</b>: medium risk</description></item>
            /// <item><description><b>2</b>: low risk</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("RiskLevel")]
            [Validation(Required=false)]
            public int? RiskLevel { get; set; }

            /// <summary>
            /// <para>The ID of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>42755</para>
            /// </summary>
            [NameInMap("RuleId")]
            [Validation(Required=false)]
            public long? RuleId { get; set; }

            /// <summary>
            /// <para>The name of the rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>rules_41</para>
            /// </summary>
            [NameInMap("RuleName")]
            [Validation(Required=false)]
            public string RuleName { get; set; }

            /// <summary>
            /// <para>The time when the rule was updated.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1684120148.0</para>
            /// </summary>
            [NameInMap("UpdateTime")]
            [Validation(Required=false)]
            public long? UpdateTime { get; set; }

        }

        /// <summary>
        /// <para>The total number of rules returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalCount")]
        [Validation(Required=false)]
        public int? TotalCount { get; set; }

    }

}
