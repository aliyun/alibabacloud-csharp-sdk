// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ModifyTransitRouterCapacityReservationsRequest : TeaModel {
        /// <summary>
        /// <para>The client token that is used to ensure the idempotence of the request.</para>
        /// <para>You can generate the token value on your client and ensure that the value is unique across different requests. The client token can contain only ASCII characters.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically uses the RequestId of the API request as the client token. The RequestId of each API request may be different.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>02fb3da4-130e-11e9-8e44-001****</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The deployment sets specified for the capacity reservation.</para>
        /// </summary>
        [NameInMap("DeploymentSets")]
        [Validation(Required=false)]
        public List<ModifyTransitRouterCapacityReservationsRequestDeploymentSets> DeploymentSets { get; set; }
        public class ModifyTransitRouterCapacityReservationsRequestDeploymentSets : TeaModel {
            /// <summary>
            /// <para>The deployment set instance ID used.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ds-badxcs*****</para>
            /// </summary>
            [NameInMap("DeploymentSetID")]
            [Validation(Required=false)]
            public string DeploymentSetID { get; set; }

            /// <summary>
            /// <para>The zone for which to modify the deployment set of the capacity reservation.</para>
            /// <list type="bullet">
            /// <item><description>To remove the deployment set, specify the zone and leave the deployment set ID empty.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai-b</para>
            /// </summary>
            [NameInMap("ZoneID")]
            [Validation(Required=false)]
            public string ZoneID { get; set; }

        }

        /// <summary>
        /// <para>The reserved capacity information for each zone.</para>
        /// </summary>
        [NameInMap("MinimumTransitRouterCapacities")]
        [Validation(Required=false)]
        public List<ModifyTransitRouterCapacityReservationsRequestMinimumTransitRouterCapacities> MinimumTransitRouterCapacities { get; set; }
        public class ModifyTransitRouterCapacityReservationsRequestMinimumTransitRouterCapacities : TeaModel {
            /// <summary>
            /// <para>The reserved capacity information for the specified zone.</para>
            /// </summary>
            [NameInMap("DataProcessGbps")]
            [Validation(Required=false)]
            public ModifyTransitRouterCapacityReservationsRequestMinimumTransitRouterCapacitiesDataProcessGbps DataProcessGbps { get; set; }
            public class ModifyTransitRouterCapacityReservationsRequestMinimumTransitRouterCapacitiesDataProcessGbps : TeaModel {
                /// <summary>
                /// <para>The target reserved capacity for the specified zone.</para>
                /// 
                /// <b>Example:</b>
                /// <para>100</para>
                /// </summary>
                [NameInMap("Target")]
                [Validation(Required=false)]
                public long? Target { get; set; }

            }

            /// <summary>
            /// <para>The zone ID for the capacity reservation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai-l</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The capacity reservations to be canceled.</para>
        /// </summary>
        [NameInMap("ResetCapacityReservations")]
        [Validation(Required=false)]
        public List<ModifyTransitRouterCapacityReservationsRequestResetCapacityReservations> ResetCapacityReservations { get; set; }
        public class ModifyTransitRouterCapacityReservationsRequestResetCapacityReservations : TeaModel {
            /// <summary>
            /// <para>The ID of the zone for which to cancel the capacity reservation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-beijing-i</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <para>The transit router instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>tr-bp1su1ytdxtataupl****</para>
        /// </summary>
        [NameInMap("TransitRouterId")]
        [Validation(Required=false)]
        public string TransitRouterId { get; set; }

        [NameInMap("Version")]
        [Validation(Required=false)]
        public string Version { get; set; }

    }

}
