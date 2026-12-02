// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class UpgradeMeshEditionPartiallyRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to continue upgrading the ASM gateway. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Upgrades the ASM gateway.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not upgrade the ASM gateway.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("ASMGatewayContinue")]
        [Validation(Required=false)]
        public bool? ASMGatewayContinue { get; set; }

        /// <summary>
        /// <para>The version to which you want to upgrade the instance. If you set this parameter, the backend checks if the target version matches this expected version. The upgrade proceeds only if the versions match. If they do not match, the <c>UpgradedVersion.NotExpected</c> fault is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>v1.15.3.118-g4712daf0-aliyun</para>
        /// </summary>
        [NameInMap("ExpectedVersion")]
        [Validation(Required=false)]
        public string ExpectedVersion { get; set; }

        /// <summary>
        /// <para>Specifies whether to perform only a precheck. If set to true, the system performs a precheck but does not start the upgrade.</para>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("PreCheck")]
        [Validation(Required=false)]
        public bool? PreCheck { get; set; }

        /// <summary>
        /// <para>The ID of the ASM instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca04bc38979214bf2882be79d39b4****</para>
        /// </summary>
        [NameInMap("ServiceMeshId")]
        [Validation(Required=false)]
        public string ServiceMeshId { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>Specifies whether to switch the instance to the Professional Edition. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>true</c>: Switches the instance to the Professional Edition.</para>
        /// </description></item>
        /// <item><description><para><c>false</c>: Does not switch the instance to the Professional Edition.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("SwitchToPro")]
        [Validation(Required=false)]
        [Obsolete]
        public bool? SwitchToPro { get; set; }

        /// <summary>
        /// <para>The list of ASM gateways to upgrade. Separate multiple gateway names with commas.</para>
        /// 
        /// <b>Example:</b>
        /// <para>istio-system:ingressgateway1,istio-system:ingressgateway2</para>
        /// </summary>
        [NameInMap("UpgradeGatewayRecords")]
        [Validation(Required=false)]
        public string UpgradeGatewayRecords { get; set; }

    }

}
