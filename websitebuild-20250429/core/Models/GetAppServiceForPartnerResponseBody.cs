// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class GetAppServiceForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the queried original design service order, including the business ID, status, and delivery flow association.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public GetAppServiceForPartnerResponseBodyModule Module { get; set; }
        public class GetAppServiceForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The ID of the original Wanxiaozhi design service order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WD20261218000000000001</para>
            /// </summary>
            [NameInMap("BizId")]
            [Validation(Required=false)]
            public string BizId { get; set; }

            /// <summary>
            /// <para>The expiration time of the original design service order. The format is yyyy-MM-dd HH:mm:ss. The string does not contain a time zone offset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2027-01-18 09:00:00</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The ESP service production business ID of the original design service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>P20261218000000000001</para>
            /// </summary>
            [NameInMap("EspBizId")]
            [Validation(Required=false)]
            public string EspBizId { get; set; }

            /// <summary>
            /// <para>The ID of the website instance bound to the original design service order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>WS20261218000000000001</para>
            /// </summary>
            [NameInMap("InstanceBizId")]
            [Validation(Required=false)]
            public string InstanceBizId { get; set; }

            /// <summary>
            /// <para>The service name recorded in the original service order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Website design service</para>
            /// </summary>
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The design type, specifications, and delivery version written to the original service order when the order was placed.</para>
            /// </summary>
            [NameInMap("Profile")]
            [Validation(Required=false)]
            public GetAppServiceForPartnerResponseBodyModuleProfile Profile { get; set; }
            public class GetAppServiceForPartnerResponseBodyModuleProfile : TeaModel {
                /// <summary>
                /// <para>The design delivery version recorded when the design service was purchased. Partners use this version to identify the delivery rules of the order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>V2.0</para>
                /// </summary>
                [NameInMap("DesignDeliveryVersion")]
                [Validation(Required=false)]
                public string DesignDeliveryVersion { get; set; }

                /// <summary>
                /// <para>The design type code recorded in the original service order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>home</para>
                /// </summary>
                [NameInMap("DesignType")]
                [Validation(Required=false)]
                public string DesignType { get; set; }

                /// <summary>
                /// <para>The service specification code recorded in the original service order.</para>
                /// 
                /// <b>Example:</b>
                /// <para>basic</para>
                /// </summary>
                [NameInMap("ServiceSpec")]
                [Validation(Required=false)]
                public string ServiceSpec { get; set; }

            }

            /// <summary>
            /// <para>The ID of the delivery flow saved by Wanxiaozhi. This value may be empty if the synchronization is not completed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>flow-design-7291</para>
            /// </summary>
            [NameInMap("Slug")]
            [Validation(Required=false)]
            public string Slug { get; set; }

            /// <summary>
            /// <para>The effective period of the original design service order. The format is yyyy-MM-dd HH:mm:ss. The character string does not contain a time zone offset.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-18 09:00:00</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The status of the original design service order. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>in_service: The service is in progress.</description></item>
            /// <item><description>finished: The service is completed.</description></item>
            /// <item><description>expired: The service has expired.</description></item>
            /// <item><description>released: The service is released.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>in_service</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the OpenAPI request, used for log troubleshooting and joint debugging.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4F795B1E-6214-4B2F-8D98-308C1CD0A6DA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
