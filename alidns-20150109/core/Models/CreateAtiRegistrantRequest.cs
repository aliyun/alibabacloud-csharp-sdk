// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Alidns20150109.Models
{
    public class CreateAtiRegistrantRequest : TeaModel {
        /// <summary>
        /// <para>The country or region to which the registrant belongs. Specify a two-letter country or region code based on GB/T 2659.1-2022.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>China</para>
        /// </summary>
        [NameInMap("Cc")]
        [Validation(Required=false)]
        public string Cc { get; set; }

        /// <summary>
        /// <para>The city where the registrant is located. The city name can be up to 255 characters in length. If the country is China, the city name must comply with GB/T 2260-2007.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("City")]
        [Validation(Required=false)]
        public string City { get; set; }

        /// <summary>
        /// <para>Ensures the idempotence of the request. Generate a unique value from your client to ensure that the value is unique across different requests. ClientToken supports only ASCII characters and can be up to 64 characters in length.</para>
        /// <remarks>
        /// <para>If you do not specify this parameter, the system automatically uses the RequestId of the API request as the ClientToken. The RequestId of each API request may vary.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>eyJhbGciOiJIUzI1NiIsInR5cC.....</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The identity document number of the registrant. The number can be up to 50 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>110123456789122341</para>
        /// </summary>
        [NameInMap("DocumentCode")]
        [Validation(Required=false)]
        public string DocumentCode { get; set; }

        /// <summary>
        /// <para>The Base64-encoded image of the identity document of the registrant. The original file size must be 50 KB to 3 MB.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Identity document image</para>
        /// </summary>
        [NameInMap("DocumentImage")]
        [Validation(Required=false)]
        public string DocumentImage { get; set; }

        /// <summary>
        /// <para>The type of the identity document of the registrant.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>SFZ</td>
        /// <td>Resident Identity Card</td>
        /// </tr>
        /// <tr>
        /// <td>HZ</td>
        /// <td>Passport</td>
        /// </tr>
        /// <tr>
        /// <td>ORG</td>
        /// <td>Organization Code Certificate</td>
        /// </tr>
        /// <tr>
        /// <td>YYZZ</td>
        /// <td>Business License</td>
        /// </tr>
        /// <tr>
        /// <td>BDDM</td>
        /// <td>Military Unit Code</td>
        /// </tr>
        /// <tr>
        /// <td>CHNSHXYD</td>
        /// <td>Unified Social Credit Code Certificate of the People&quot;s Republic of China</td>
        /// </tr>
        /// <tr>
        /// <td>GAJMTX</td>
        /// <td>Mainland Travel Permit for Hong Kong and Macao Residents</td>
        /// </tr>
        /// <tr>
        /// <td>GAJZZ</td>
        /// <td>Residence Permit for Hong Kong and Macao Residents</td>
        /// </tr>
        /// <tr>
        /// <td>GATLYCZD</td>
        /// <td>Approval and Registration Certificate for Resident Representative Offices of Tourism Departments in Hong Kong, Macao, and Taiwan Regions</td>
        /// </tr>
        /// <tr>
        /// <td>GAXWZNDJ</td>
        /// <td>Registration Certificate for Resident Journalist Offices of Hong Kong and Macao News Agencies in the Mainland</td>
        /// </tr>
        /// <tr>
        /// <td>GZJGZY</td>
        /// <td>Notary Public Practice Certificate</td>
        /// </tr>
        /// <tr>
        /// <td>JDDWFW</td>
        /// <td>License for Paid External Services of Military Units</td>
        /// </tr>
        /// <tr>
        /// <td>JGZ</td>
        /// <td>Military Officer Certificate</td>
        /// </tr>
        /// <tr>
        /// <td>JJHFR</td>
        /// <td>Registration Certificate for Foundation Legal Persons</td>
        /// </tr>
        /// <tr>
        /// <td>LSZY</td>
        /// <td>Law Firm Practice License</td>
        /// </tr>
        /// <tr>
        /// <td>MBFQY</td>
        /// <td>Registration Certificate for Private Non-Enterprise Units</td>
        /// </tr>
        /// <tr>
        /// <td>MBXXBX</td>
        /// <td>School Running License for Private Schools</td>
        /// </tr>
        /// <tr>
        /// <td>NCJTJJZZ</td>
        /// <td>Registration Certificate for Rural Collective Economic Organizations</td>
        /// </tr>
        /// <tr>
        /// <td>QTTYDM</td>
        /// <td>Other - Unified Social Credit Code</td>
        /// </tr>
        /// <tr>
        /// <td>SFJD</td>
        /// <td>Judicial Appraisal License</td>
        /// </tr>
        /// <tr>
        /// <td>SHTTFR</td>
        /// <td>Registration Certificate for Social Group Legal Persons</td>
        /// </tr>
        /// <tr>
        /// <td>SHFWJG</td>
        /// <td>Registration Certificate for Social Service Agencies</td>
        /// </tr>
        /// <tr>
        /// <td>SYDWFR</td>
        /// <td>Legal Person Certificate for Public Institutions</td>
        /// </tr>
        /// <tr>
        /// <td>TYDM</td>
        /// <td>Unified Social Credit Code Certificate</td>
        /// </tr>
        /// <tr>
        /// <td>YLJGZY</td>
        /// <td>Medical Institution Practice License</td>
        /// </tr>
        /// <tr>
        /// <td>ZCWYHDJZ</td>
        /// <td>Registration Certificate for Arbitration Commissions</td>
        /// </tr>
        /// <tr>
        /// <td>ZJCS</td>
        /// <td>Registration Certificate for Religious Activity Venues</td>
        /// </tr>
        /// <tr>
        /// <td>BJWSXX</td>
        /// <td>School Running License for Children&quot;s Schools of Foreign Diplomatic Missions in Beijing</td>
        /// </tr>
        /// <tr>
        /// <td>JWJG</td>
        /// <td>Certificate of Overseas Institution</td>
        /// </tr>
        /// <tr>
        /// <td>JWFZFDBJ</td>
        /// <td>Registration Certificate for Representative Offices of Overseas Non-Governmental Organizations</td>
        /// </tr>
        /// <tr>
        /// <td>WGCZJG</td>
        /// <td>Registration Certificate for Resident Representative Offices of Foreign Enterprises</td>
        /// </tr>
        /// <tr>
        /// <td>WGZHWH</td>
        /// <td>Registration Certificate for Foreign Cultural Centers in China</td>
        /// </tr>
        /// <tr>
        /// <td>WGZHXWJG</td>
        /// <td>Certificate for Foreign News Agencies in China</td>
        /// </tr>
        /// <tr>
        /// <td>WJLSFZ</td>
        /// <td>Foreign Permanent Resident ID Card</td>
        /// </tr>
        /// <tr>
        /// <td>WLCZJG</td>
        /// <td>Approval and Registration Certificate for Resident Representative Offices of Foreign Government Tourism Departments</td>
        /// </tr>
        /// <tr>
        /// <td>QT</td>
        /// <td>Other</td>
        /// </tr>
        /// </tbody></table>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SFZ</para>
        /// </summary>
        [NameInMap("DocumentType")]
        [Validation(Required=false)]
        public string DocumentType { get; set; }

        /// <summary>
        /// <para>The email address. The email address can be up to 300 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><a href="mailto:example@example.com">example@example.com</a></para>
        /// </summary>
        [NameInMap("Email")]
        [Validation(Required=false)]
        public string Email { get; set; }

        /// <summary>
        /// <para>The name of the registrant. The name can be up to 255 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>John Doe</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The contact phone number of the registrant. The phone number can be up to 128 characters in length. If the country is China, the area code for non-mobile phone numbers must match the city.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>13112345678</para>
        /// </summary>
        [NameInMap("Phone")]
        [Validation(Required=false)]
        public string Phone { get; set; }

        /// <summary>
        /// <para>The province where the registrant is located. The province name can be up to 255 characters in length. If the country is China, the province name must comply with GB/T 2260-2007.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Zhejiang</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The street address of the registrant. The address can be up to 255 characters in length.</para>
        /// 
        /// <b>Example:</b>
        /// <para>XX District, XX Street</para>
        /// </summary>
        [NameInMap("Street")]
        [Validation(Required=false)]
        public string Street { get; set; }

    }

}
