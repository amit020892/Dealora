import React from 'react';
import { SafeAreaView, ScrollView, StatusBar, StyleSheet, Text, View } from 'react-native';

const categories = [
  { name: 'Food & Dining', icon: '☕', color: '#FCE7D8' },
  { name: 'Travel', icon: '✈️', color: '#E0EDFF' },
  { name: 'Beauty', icon: '✨', color: '#F4E6FF' },
  { name: 'Activities', icon: '🎟️', color: '#DDF3E8' },
  { name: 'Shopping', icon: '🛍️', color: '#FFF0C9' },
];

export default function App() {
  return (
    <SafeAreaView style={styles.safeArea}>
      <StatusBar barStyle="dark-content" backgroundColor="#FFF9F3" />
      <ScrollView contentContainerStyle={styles.content}>
        <View style={styles.header}>
          <View>
            <Text style={styles.eyebrow}>DISCOVER DEALS. UNLOCK EXPERIENCES.</Text>
            <Text style={styles.brand}>Dealora</Text>
          </View>
          <View style={styles.locationPill}><Text style={styles.locationText}>⌖  Patna</Text></View>
        </View>
        <View style={styles.hero}>
          <Text style={styles.heroEyebrow}>GOOD THINGS, BETTER PRICES</Text>
          <Text style={styles.heroTitle}>Make room for{ '\n' }something exciting.</Text>
          <Text style={styles.heroCopy}>Discover handpicked experiences and offers from businesses around you.</Text>
          <View style={styles.searchBox}><Text style={styles.searchHint}>⌕  Search experiences, places and more</Text></View>
        </View>
        <View style={styles.sectionHeader}>
          <Text style={styles.sectionTitle}>Explore categories</Text><Text style={styles.sectionAction}>See all</Text>
        </View>
        <View style={styles.categoryList}>
          {categories.map((item) => (
            <View key={item.name} style={styles.categoryCard}>
              <View style={[styles.categoryIcon, { backgroundColor: item.color }]}><Text style={styles.categoryEmoji}>{item.icon}</Text></View>
              <Text style={styles.categoryName}>{item.name}</Text>
            </View>
          ))}
        </View>
        <View style={styles.sectionHeader}>
          <Text style={styles.sectionTitle}>Deals worth discovering</Text><Text style={styles.sectionAction}>View all</Text>
        </View>
        <View style={styles.emptyCard}>
          <Text style={styles.emptyTitle}>Great deals are on their way</Text>
          <Text style={styles.emptyCopy}>Live offers will appear here after the mobile app is connected to the shared Dealora API.</Text>
        </View>
        <Text style={styles.footer}>A better way to discover your next experience.</Text>
      </ScrollView>
    </SafeAreaView>
  );
}

const styles = StyleSheet.create({
  safeArea:{flex:1,backgroundColor:'#FFF9F3'},
  content:{paddingHorizontal:22,paddingTop:18,paddingBottom:42},
  header:{flexDirection:'row',justifyContent:'space-between',alignItems:'center',marginBottom:25},
  eyebrow:{color:'#9A6A4B',fontSize:9,letterSpacing:1.1,fontWeight:'700'},
  brand:{color:'#24201D',fontSize:29,fontWeight:'800',letterSpacing:-1.2,marginTop:3},
  locationPill:{backgroundColor:'#FFFFFF',borderRadius:20,paddingHorizontal:13,paddingVertical:9,borderWidth:1,borderColor:'#F0E7DF'},
  locationText:{color:'#51463E',fontWeight:'600',fontSize:12},
  hero:{backgroundColor:'#34251F',borderRadius:25,padding:23,overflow:'hidden'},
  heroEyebrow:{color:'#F3B98D',fontSize:10,fontWeight:'800',letterSpacing:1.1},
  heroTitle:{color:'#FFFFFF',fontSize:31,lineHeight:36,fontWeight:'800',letterSpacing:-0.8,marginTop:12},
  heroCopy:{color:'#E6D9D2',fontSize:13,lineHeight:20,marginTop:10,maxWidth:275},
  searchBox:{backgroundColor:'#FFFFFF',borderRadius:13,paddingHorizontal:14,paddingVertical:14,marginTop:23},
  searchHint:{color:'#8D8580',fontSize:12},
  sectionHeader:{flexDirection:'row',justifyContent:'space-between',alignItems:'center',marginTop:29,marginBottom:14},
  sectionTitle:{color:'#29231F',fontSize:18,fontWeight:'800',letterSpacing:-0.4},
  sectionAction:{color:'#B65F32',fontSize:12,fontWeight:'700'},
  categoryList:{flexDirection:'row',flexWrap:'wrap',justifyContent:'space-between',rowGap:15},
  categoryCard:{width:'31%',alignItems:'center'},
  categoryIcon:{width:66,height:66,borderRadius:21,alignItems:'center',justifyContent:'center'},
  categoryEmoji:{fontSize:27},
  categoryName:{color:'#51463E',fontSize:10,fontWeight:'600',textAlign:'center',marginTop:7},
  emptyCard:{backgroundColor:'#FFFFFF',borderRadius:18,borderWidth:1,borderColor:'#F0E7DF',padding:19},
  emptyTitle:{color:'#34251F',fontSize:15,fontWeight:'800'},
  emptyCopy:{color:'#82766E',fontSize:12,lineHeight:18,marginTop:6},
  footer:{color:'#A49A92',fontSize:11,textAlign:'center',marginTop:30}
});
