// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyServerlessAuthToMachineRequest : TeaModel {
        /// <summary>
        /// <para>The query conditions for applications.</para>
        /// 
        /// <b>Example:</b>
        /// <para>**7ad7e3a</para>
        /// </summary>
        [NameInMap("AppCriteria")]
        [Validation(Required=false)]
        public string AppCriteria { get; set; }

        /// <summary>
        /// <para>The instance type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>SERVERLESS</b>: Serverless asset.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>SERVERLESS</para>
        /// </summary>
        [NameInMap("AuthItem")]
        [Validation(Required=false)]
        public string AuthItem { get; set; }

        /// <summary>
        /// <para>Specifies whether to enable auto-binding. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: disabled.</description></item>
        /// <item><description><b>1</b>: enabled.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AutoBind")]
        [Validation(Required=false)]
        public int? AutoBind { get; set; }

        /// <summary>
        /// <para>A value of true indicates that the pay-as-you-go and Serverless modules are automatically enabled before binding. This may incur fees and requires customer confirmation. In FUNCTION mode, enabling may be triggered even if there are no pods, as long as valid function bindings exist. Other modes require valid assets to be bound. Unbinding only does not trigger enabling. If this parameter is not specified or is set to false, the original behavior is maintained. This parameter cannot be used together with PreBind=1. If ServerlessOpening is returned, retry the binding later.</para>
        /// </summary>
        [NameInMap("AutoOpenServerless")]
        [Validation(Required=false)]
        public bool? AutoOpenServerless { get; set; }

        /// <summary>
        /// <para>Specifies whether to bind all assets. Default value: <b>false</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>true</b>: yes.</description></item>
        /// <item><description><b>false</b>: no.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("BindAll")]
        [Validation(Required=false)]
        public bool? BindAll { get; set; }

        /// <summary>
        /// <para>The list of application IDs to bind.</para>
        /// <remarks>
        /// <para>You can obtain the application IDs by calling the <a href="~~ListMachineApps~~">ListMachineApps</a> operation.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("BindAppList")]
        [Validation(Required=false)]
        public List<string> BindAppList { get; set; }

        /// <summary>
        /// <para>The asset type to operate. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>INSTANCE</b>: instance.</description></item>
        /// <item><description><b>APP</b>: application.</description></item>
        /// </list>
        /// <para>This parameter is required when you manage Serverless asset authorizations.</para>
        /// 
        /// <b>Example:</b>
        /// <para>APP</para>
        /// </summary>
        [NameInMap("BindAssetType")]
        [Validation(Required=false)]
        public string BindAssetType { get; set; }

        /// <summary>
        /// <para>Specifies the MicroSandbox template IDs for TEMPLATE mode or the Function Compute (FC) function IDs of the current account for FUNCTION mode. Each ID can be up to 64 characters in length. You can bind a function even if it has no running instances. Subsequent instances inherit the authorization based on the AutoBind rule.</para>
        /// </summary>
        [NameInMap("BindTemplateIdList")]
        [Validation(Required=false)]
        public List<string> BindTemplateIdList { get; set; }

        /// <summary>
        /// <para>The list of asset UUIDs to bind.</para>
        /// </summary>
        [NameInMap("BindUuidList")]
        [Validation(Required=false)]
        public List<string> BindUuidList { get; set; }

        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request. You must use different tokens for different requests. The token can contain only ASCII characters and cannot exceed 64 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-0016e04115b</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>Specifies the conditions for searching assets. This parameter is in JSON format. Pay attention to the case sensitivity when entering the parameter.</para>
        /// <remarks>
        /// <para>You can search for assets by using conditions such as the instance ID, instance name, VPC ID, region, and public IP address. You can call the <a href="~~DescribeCriteria~~">DescribeCriteria</a> operation to query the supported search conditions.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;vulStatus&quot;,&quot;value&quot;:&quot;YES&quot;,&quot;logicalExp&quot;:&quot;AND&quot;}]</para>
        /// </summary>
        [NameInMap("Criteria")]
        [Validation(Required=false)]
        public string Criteria { get; set; }

        /// <summary>
        /// <para>Specifies whether to only precheck the request. Valid values: true: only prechecks the request and does not perform the actual operation. false: performs the actual operation.</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Specifies the logical relationship among multiple search conditions. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>OR</b>: indicates the logical <b>OR</b> relationship among multiple conditions.</description></item>
        /// <item><description><b>AND</b>: indicates the logical <b>AND</b> relationship among multiple conditions.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OR</para>
        /// </summary>
        [NameInMap("LogicalExp")]
        [Validation(Required=false)]
        public string LogicalExp { get; set; }

        /// <summary>
        /// <para>The NTM version code for pre-binding.</para>
        /// 
        /// <b>Example:</b>
        /// <para>level2</para>
        /// </summary>
        [NameInMap("NtmVersion")]
        [Validation(Required=false)]
        public string NtmVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform a pre-bind operation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>0</b>: no.</description></item>
        /// <item><description><b>1</b>: yes.</description></item>
        /// </list>
        /// <remarks>
        /// <para>After pre-binding is enabled, the system automatically binds the corresponding version of authorizations to the specified server after the purchase is completed.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PreBind")]
        [Validation(Required=false)]
        public int? PreBind { get; set; }

        /// <summary>
        /// <para>The ID of the pre-bind order.</para>
        /// 
        /// <b>Example:</b>
        /// <para>233016**0482</para>
        /// </summary>
        [NameInMap("PreBindOrderId")]
        [Validation(Required=false)]
        public long? PreBindOrderId { get; set; }

        /// <summary>
        /// <para>The UID of the associated resource directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>123456</para>
        /// </summary>
        [NameInMap("ResourceDirectoryUid")]
        [Validation(Required=false)]
        public long? ResourceDirectoryUid { get; set; }

        /// <summary>
        /// <para>The list of application IDs to unbind.</para>
        /// <remarks>
        /// <para>You can obtain the application IDs by calling the <a href="~~ListMachineApps~~">ListMachineApps</a> operation.</para>
        /// </remarks>
        /// </summary>
        [NameInMap("UnBindAppList")]
        [Validation(Required=false)]
        public List<string> UnBindAppList { get; set; }

        /// <summary>
        /// <para>Specifies the MicroSandbox template IDs to unbind and deactivate the corresponding continuous binding rules when BindAssetType is set to TEMPLATE. For FUNCTION mode, specifies the FC function IDs of the current customer. Each ID can be up to 64 characters in length. This unbinds the matched pods and stops subsequent authorization inheritance.</para>
        /// </summary>
        [NameInMap("UnBindTemplateIdList")]
        [Validation(Required=false)]
        public List<string> UnBindTemplateIdList { get; set; }

        /// <summary>
        /// <para>The list of asset UUIDs to unbind.</para>
        /// </summary>
        [NameInMap("UnBindUuidList")]
        [Validation(Required=false)]
        public List<string> UnBindUuidList { get; set; }

    }

}
