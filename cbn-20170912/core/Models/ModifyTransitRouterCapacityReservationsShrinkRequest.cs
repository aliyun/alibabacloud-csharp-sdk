// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cbn20170912.Models
{
    public class ModifyTransitRouterCapacityReservationsShrinkRequest : TeaModel {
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
        public string DeploymentSetsShrink { get; set; }

        /// <summary>
        /// <para>The reserved capacity information for each zone.</para>
        /// </summary>
        [NameInMap("MinimumTransitRouterCapacities")]
        [Validation(Required=false)]
        public string MinimumTransitRouterCapacitiesShrink { get; set; }

        /// <summary>
        /// <para>The capacity reservations to be canceled.</para>
        /// </summary>
        [NameInMap("ResetCapacityReservations")]
        [Validation(Required=false)]
        public string ResetCapacityReservationsShrink { get; set; }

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
