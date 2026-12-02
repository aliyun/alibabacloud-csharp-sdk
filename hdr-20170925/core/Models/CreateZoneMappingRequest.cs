// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class CreateZoneMappingRequest : TeaModel {
        /// <summary>
        /// <para>The zone ID of the production site. In non-cloud-to-Alibaba Cloud (onpremise2cloud) scenarios, the production site may not have a zone ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hongkong-d</para>
        /// </summary>
        [NameInMap("PrimaryZoneId")]
        [Validation(Required=false)]
        public string PrimaryZoneId { get; set; }

        /// <summary>
        /// <para>The zone ID of the disaster recovery site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hongkong-c</para>
        /// </summary>
        [NameInMap("SecondaryZoneId")]
        [Validation(Required=false)]
        public string SecondaryZoneId { get; set; }

        /// <summary>
        /// <para>The ID of the site pair.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>s-0007l1j3pd3vpljjlpv3</para>
        /// </summary>
        [NameInMap("SitePairId")]
        [Validation(Required=false)]
        public string SitePairId { get; set; }

    }

}
